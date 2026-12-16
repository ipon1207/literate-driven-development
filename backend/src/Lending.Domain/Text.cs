namespace Lending.Domain;

internal static class Text
{
    /// <summary>前後の空白を除き、空でなく長すぎないことを確かめる。</summary>
    public static string Require(string value, string label, int maxLength)
    {
        var text = value.Trim();
        return text.Length switch
        {
            0 => throw new RuleViolationException($"{label}を入力してください。"),
            // 制御文字は見えず、NUL は PostgreSQL にも保存できない
            _ when text.Any(char.IsControl) => throw new RuleViolationException($"{label}に使えない文字が含まれています。"),
            var length when length > maxLength =>
                throw new RuleViolationException($"{label}は{maxLength}文字以内で入力してください。"),
            _ => text,
        };
    }
}
