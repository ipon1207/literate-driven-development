namespace Lending.Domain;

/// <summary>業務ルールに反する操作を断ったことを表す。</summary>
/// <remarks>
/// 不具合ではなく想定内の拒否なので、API 層はこの例外だけを 409 に変換する。
/// それ以外の例外は 500 のまま残し、不具合を見逃さないようにする。
/// </remarks>
/// <param name="message">利用者にそのまま見せられる、断った理由。</param>
public sealed class RuleViolationException(string message) : Exception(message);
