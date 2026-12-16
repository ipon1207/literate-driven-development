using System.Runtime.CompilerServices;

namespace Lending.Infrastructure;

/// <summary>貸出を PostgreSQL に保存する層。</summary>
/// <remarks>
/// <para>
/// 業務ルールの大半は <see cref="Lending.Domain.Loan"/> が守る。
/// 同時に届いた操作の衝突のように、1件の貸出だけを見ても分からないことは、この層が DB の制約で守る。
/// </para>
/// <para>制約を業務の言葉に直す場所は <see cref="LendingStore"/> にまとめてある。</para>
/// </remarks>
[CompilerGenerated]
internal static class NamespaceDoc;
