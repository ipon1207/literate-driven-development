using Lending.Domain.Loans;
using Lending.Domain.Reservations;
using Lending.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Lending.Api.Features.Loans;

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
    public required string MemberName { get; init; }

    /// <summary>返却期限。当日の返却は期限内とみなす。</summary>
    public required DateOnly DueOn { get; init; }

    /// <summary>サーバーの今日の日付から見た状態。</summary>
    public required LoanStatus Status { get; init; }

    /// <summary>今、延長できるかどうか。</summary>
    /// <remarks>延長の条件を画面側に書き写さずに済むよう、サーバーで判定して渡す。</remarks>
    public required bool CanExtend { get; init; }

    /// <summary>条件に合う貸出を、返却期限の近い順に読み込む。</summary>
    internal static async Task<LoanResponse[]> LoadAsync(
        LendingDbContext db, IQueryable<Loan> loans, DateOnly today, CancellationToken cancellation)
    {
        var rows = await loans.AsNoTracking()
            .OrderBy(loan => loan.DueOn).ThenBy(loan => loan.Id)
            .Select(loan => new
            {
                Loan = loan,
                EquipmentName = loan.Equipment.Name,
                MemberName = loan.Member.Name,
                IsAwaited = db.Reservations.Any(reservation =>
                    reservation.EquipmentId == loan.EquipmentId && reservation.Status == ReservationStatus.Waiting),
            })
            .ToListAsync(cancellation);
        return [.. rows.Select(row => new LoanResponse
        {
            Id = row.Loan.Id,
            EquipmentName = row.EquipmentName,
            MemberName = row.MemberName,
            DueOn = row.Loan.DueOn,
            Status = row.Loan.StatusOn(today),
            CanExtend = row.Loan.CanExtendOn(today, row.IsAwaited),
        })];
    }
}
