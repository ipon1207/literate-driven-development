using System.Runtime.CompilerServices;

namespace Lending.Api;

/// <summary>業務ルールを HTTP で使えるようにする層。</summary>
/// <remarks>
/// <para>
/// 操作1つにつきフォルダーを1つ作り、入口、入力、処理をまとめて置く。
/// 1つの操作を変えるときに、開く場所を1か所にするため。
/// </para>
/// <para>
/// 操作どうしは互いに参照しない。同じ業務の中で共有する物は、その業務のフォルダーの直下に置く。
/// </para>
/// </remarks>
[CompilerGenerated]
internal static class NamespaceDoc;
