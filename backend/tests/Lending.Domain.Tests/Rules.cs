namespace Lending.Domain.Tests;

internal static class Rules
{
    /// <summary>断られることと、利用者に見せる理由の両方を確かめる。取り違えた理由は、断らないのと同じくらい困る。</summary>
    public static void Rejects(string reason, Action operation) =>
        Assert.Equal(reason, Assert.Throws<RuleViolationException>(operation).Message);
}
