#:package Microsoft.CodeAnalysis.CSharp@5.0.0
#:property PublishAot=false

// C# のソースをコンパイラで解析し、操作ごとに使うテーブルと、名前空間どうしの依存を JSON で書き出す。
// 操作（スライス）どうしが参照し合っていたら、生成を止める。

using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

const string Features = "Lending.Api.Features";
var source = Path.GetFullPath(args[0]);
var compilation = Compile(source);
var errors = compilation.GetDiagnostics().Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error).ToArray();
if (errors.Length > 0)
{
    throw new InvalidOperationException($"解析できません。\n{string.Join('\n', errors.Take(10))}");
}

var context = compilation.GetTypeByMetadataName("Lending.Infrastructure.LendingDbContext")!;
var entities = context.GetMembers().OfType<IPropertySymbol>()
    .Select(property => property.Type).OfType<INamedTypeSymbol>()
    .Where(type => type.Name == "DbSet")
    .Select(type => type.TypeArguments[0])
    .ToHashSet(SymbolEqualityComparer.Default);

var dependencies = compilation.SyntaxTrees
    .SelectMany(tree => tree.GetRoot().DescendantNodes().OfType<BaseTypeDeclarationSyntax>())
    .SelectMany(type => ReferencedSymbols(type).Select(symbol => (
        From: NamespaceOf(compilation.GetSemanticModel(type.SyntaxTree).GetDeclaredSymbol(type)!),
        To: NamespaceOf(symbol))))
    .Where(edge => edge.From != edge.To && edge.To.StartsWith("Lending.", StringComparison.Ordinal))
    .Distinct().Order()
    .ToArray();

var violations = dependencies.Where(edge =>
    edge.From.StartsWith(Features, StringComparison.Ordinal)
    && edge.To.StartsWith(Features, StringComparison.Ordinal)
    // 自分を含む業務のフォルダーの直下にある物だけは、共有してよい
    && !edge.From.StartsWith(edge.To + ".", StringComparison.Ordinal)).ToArray();
if (violations.Length > 0)
{
    throw new InvalidOperationException("操作どうしは参照できません。共有する物は業務のフォルダーの直下か、ドメインに置いてください。\n"
        + string.Join('\n', violations.Select(edge => $"  {edge.From} → {edge.To}")));
}

var operations = compilation.GetSymbolsWithName(name => name.EndsWith("Endpoint", StringComparison.Ordinal), SymbolFilter.Type)
    .OfType<INamedTypeSymbol>()
    .Where(type => type.TypeKind == TypeKind.Class)
    .Select(type => new
    {
        Namespace = NamespaceOf(type),
        Type = type.ToDisplayString(),
        Entities = TouchedEntities(type.GetMembers("Handle").OfType<IMethodSymbol>().Single()),
    })
    .OrderBy(operation => operation.Namespace, StringComparer.Ordinal);

var output = Path.GetFullPath(args[1]);
Directory.CreateDirectory(Path.GetDirectoryName(output)!);
File.WriteAllText(output, JsonSerializer.Serialize(
    new { operations, dependencies = dependencies.Select(edge => new { edge.From, edge.To }) },
    new JsonSerializerOptions(JsonSerializerDefaults.Web)));

// 処理から呼び出しをたどり、読み書きしうるテーブルのエンティティを集める。
string[] TouchedEntities(IMethodSymbol start)
{
    var found = new HashSet<string>();
    var visited = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
    var queue = new Queue<ISymbol>([start]);
    while (queue.TryDequeue(out var member))
    {
        if (!visited.Add(member))
        {
            continue;
        }

        foreach (var symbol in member.DeclaringSyntaxReferences.SelectMany(reference => ReferencedSymbols(reference.GetSyntax())))
        {
            if (symbol is IPropertySymbol property)
            {
                var type = property.Type is INamedTypeSymbol { Name: "DbSet" } set ? set.TypeArguments[0] : property.Type;
                if (entities.Contains(type))
                {
                    found.Add(type.ToDisplayString());
                }
            }

            if (symbol is IMethodSymbol or IPropertySymbol)
            {
                queue.Enqueue((symbol as IMethodSymbol)?.ReducedFrom ?? symbol.OriginalDefinition);
            }
        }
    }

    return [.. found.Order(StringComparer.Ordinal)];
}

IEnumerable<ISymbol> ReferencedSymbols(SyntaxNode node)
{
    var model = compilation.GetSemanticModel(node.SyntaxTree);
    return node.DescendantNodes().OfType<SimpleNameSyntax>()
        .Select(name => model.GetSymbolInfo(name).Symbol)
        .Where(symbol => symbol is INamedTypeSymbol or IMethodSymbol or IPropertySymbol or IFieldSymbol)
        .Select(symbol => symbol!);
}

static string NamespaceOf(ISymbol symbol) => symbol.ContainingNamespace?.ToDisplayString() ?? "";

static CSharpCompilation Compile(string source)
{
    var options = CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.Latest);
    var trees = Directory.EnumerateFiles(source, "*.cs", SearchOption.AllDirectories)
        .Where(path => path.EndsWith(".GlobalUsings.g.cs", StringComparison.Ordinal)
            || !path.Split(Path.DirectorySeparatorChar).Any(part => part is "obj" or "bin"))
        .Select(path => CSharpSyntaxTree.ParseText(File.ReadAllText(path), options, path));

    var runtime = Path.GetDirectoryName(typeof(object).Assembly.Location)!;
    var web = Path.Combine(runtime, "..", "..", "Microsoft.AspNetCore.App", Path.GetFileName(runtime));
    var packages = Path.Combine(source, "Lending.Api", "bin", "Debug", "net10.0");
    var references = new[] { packages, web, runtime }
        .SelectMany(directory => Directory.EnumerateFiles(directory, "*.dll"))
        .Where(path => !Path.GetFileName(path).StartsWith("Lending.", StringComparison.Ordinal))
        .DistinctBy(Path.GetFileName)
        .Where(IsManaged)
        .Select(path => MetadataReference.CreateFromFile(path));
    return CSharpCompilation.Create("Lending", trees, references,
        new CSharpCompilationOptions(OutputKind.ConsoleApplication, nullableContextOptions: NullableContextOptions.Enable));
}

static bool IsManaged(string path)
{
    try
    {
        System.Reflection.AssemblyName.GetAssemblyName(path);
        return true;
    }
    catch (BadImageFormatException)
    {
        return false;
    }
}
