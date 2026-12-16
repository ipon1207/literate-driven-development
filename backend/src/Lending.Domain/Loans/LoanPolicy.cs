namespace Lending.Domain.Loans;

/// <summary>貸出の期間と回数を決める数字の置き場所。</summary>
/// <remarks>
/// 数字を <see cref="Loan"/> の中に散らさないのは、規程が変わったときに
/// 読む場所と直す場所を1つにするため。
/// </remarks>
public static class LoanPolicy
{
    /// <summary>貸出日から返却期限までの日数。</summary>
    /// <remarks>
    /// この長さにしているのは、出張や検証作業の多くがこの期間に収まり、
    /// 同じ曜日に返せて覚えやすいため。
    /// </remarks>
    public const int LoanDays = 14;

    /// <summary>1回の延長で延びる日数。</summary>
    public const int ExtensionDays = 7;

    /// <summary>1件の貸出で延長できる回数の上限。</summary>
    /// <remarks>無制限にすると、待っている人に順番が回らなくなる。</remarks>
    public const int MaxExtensions = 1;

    /// <summary>1人が同時に借りられる件数の上限。</summary>
    /// <remarks>備品の数が限られているので、1人に集中させない。</remarks>
    public const int MaxOpenLoans = 3;
}
