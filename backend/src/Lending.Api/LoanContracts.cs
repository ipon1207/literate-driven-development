using Lending.Domain;

namespace Lending.Api;

/// <summary>備品を借りるときに送る内容。</summary>
public sealed record BorrowRequest
{
    /// <summary>借りる備品の識別子。</summary>
    public required Guid EquipmentId { get; init; }

    /// <summary>借りる人の名前。</summary>
    /// <example>佐藤</example>
    public required string Borrower { get; init; }
}

/// <summary>画面に返す貸出の情報。</summary>
/// <remarks>
/// ドメインの <see cref="Loan"/> を直接返さないのは、内部の変更が
/// そのまま API の破壊的変更になるのを防ぐため。
/// </remarks>
public sealed record LoanResponse
{
    /// <summary>貸出を一意に識別する値。</summary>
    public required Guid Id { get; init; }

    /// <summary>借りた備品の名前。</summary>
    /// <example>プロジェクター</example>
    public required string EquipmentName { get; init; }

    /// <summary>借りた人の名前。</summary>
    /// <example>佐藤</example>
    public required string Borrower { get; init; }

    /// <summary>返却期限。当日の返却は期限内とみなす。</summary>
    public required DateOnly DueOn { get; init; }

    /// <summary>サーバーの今日の日付から見た状態。</summary>
    public required LoanStatus Status { get; init; }

    /// <summary>今、延長できるかどうか。</summary>
    /// <remarks>延長の条件を画面側に書き写さずに済むよう、サーバーで判定して渡す。</remarks>
    public required bool CanExtend { get; init; }

    internal static LoanResponse From(Loan loan, DateOnly today)
    {
        var status = loan.StatusOn(today);
        return new LoanResponse
        {
            Id = loan.Id,
            EquipmentName = loan.Equipment.Name,
            Borrower = loan.Borrower,
            DueOn = loan.DueOn,
            Status = status,
            CanExtend = status == LoanStatus.Active && loan.ExtensionCount < LoanPolicy.MaxExtensions,
        };
    }
}
