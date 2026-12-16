#:project ../../backend/src/Lending.Infrastructure
#:property PublishAot=false

// EF Core のモデルから、テーブル定義を JSON で書き出す。DB には接続しない。
// 図と説明の組み立ては docs/weave が行う。

using System.Text.Json;
using Lending.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

using var db = new LendingDbContextFactory().CreateDbContext([]);
var model = db.GetService<IDesignTimeModel>().Model;

var tables = model.GetEntityTypes().Where(entity => entity.GetTableName() is not null).Select(entity => new
{
    Name = entity.GetTableName(),
    Type = entity.ClrType.FullName,
    Group = entity.ClrType.Namespace,
    Columns = entity.GetProperties()
        // PostgreSQL が自動で持つ列は、設計したものではないので載せない
        .Where(property => property.GetColumnName() != "xmin")
        .Select(property => new
        {
            Name = property.GetColumnName(),
            Property = property.Name,
            Type = property.GetColumnType(),
            Nullable = property.IsColumnNullable(),
            IsPrimaryKey = property.IsPrimaryKey(),
            IsForeignKey = property.IsForeignKey(),
            IsUnique = property.GetContainingIndexes().Any(index =>
                index.IsUnique && index.Properties.Count == 1 && index.GetFilter() is null),
        }),
    ForeignKeys = entity.GetForeignKeys().Select(key => new
    {
        Parent = key.PrincipalEntityType.GetTableName(),
        key.IsRequired,
        key.IsUnique,
        Verb = key.FindAnnotation(ErDiagram.VerbAnnotation)?.Value
            ?? throw new InvalidOperationException(
                $"{entity.GetTableName()} から {key.PrincipalEntityType.GetTableName()} への外部キーに、関係を表す動詞（{ErDiagram.VerbAnnotation}）がありません。"),
    }),
    Indexes = entity.GetIndexes().Select(index => new
    {
        Name = index.GetDatabaseName(),
        Columns = index.Properties.Select(property => property.GetColumnName()),
        index.IsUnique,
        Filter = index.GetFilter(),
    }),
});

var output = Path.GetFullPath(args[0]);
Directory.CreateDirectory(Path.GetDirectoryName(output)!);
File.WriteAllText(output, JsonSerializer.Serialize(tables, new JsonSerializerOptions(JsonSerializerDefaults.Web)));
