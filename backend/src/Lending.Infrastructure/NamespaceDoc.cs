using System.Runtime.CompilerServices;

namespace Lending.Infrastructure;

/// <summary>業務の記録を PostgreSQL に保存する層。</summary>
/// <remarks>
/// <para>
/// 1つの備品に対する操作は <see cref="EquipmentOperations"/> を通し、1件ずつ順番に処理する。
/// 判断の材料を集めてから保存するまでの間に、ほかの操作で状況が変わるのを防ぐため。
/// </para>
/// <para>テーブルの定義は、業務のまとまりごとの名前空間に分けてある。</para>
/// </remarks>
[CompilerGenerated]
internal static class NamespaceDoc;
