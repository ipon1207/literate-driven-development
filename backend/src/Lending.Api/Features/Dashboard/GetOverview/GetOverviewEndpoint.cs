using Lending.Domain.Loans;
using Lending.Domain.Reservations;
using Lending.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Lending.Api.Features.Dashboard.GetOverview;

/// <inheritdoc cref="Handle" />
public sealed class GetOverviewEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static RouteHandlerBuilder Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/overview", Handle);

    /// <summary>全体の様子を見る</summary>
    /// <remarks>一覧を全部読み込まなくても、対応が必要な件数が分かるようにする。</remarks>
    /// <param name="db">読み書きに使う接続。</param>
    /// <param name="clock">今日の日付を知るための時計。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <response code="200">件数のまとまり。</response>
    public static async Task<Ok<OverviewResponse>> Handle(
        LendingDbContext db,
        TimeProvider clock,
        CancellationToken cancellation)
    {
        var today = clock.Today();
        var openLoans = db.Loans.Where(loan => loan.ReturnedOn == null);
        return TypedResults.Ok(new OverviewResponse
        {
            Equipment = await db.Equipment.CountAsync(cancellation),
            OnLoan = await openLoans.CountAsync(cancellation),
            Overdue = (await openLoans.AsNoTracking().ToListAsync(cancellation))
                .Count(loan => loan.StatusOn(today) == LoanStatus.Overdue),
            Waiting = await db.Reservations.CountAsync(
                reservation => reservation.Status == ReservationStatus.Waiting, cancellation),
            UnderRepair = await db.Repairs.CountAsync(repair => repair.CompletedOn == null, cancellation),
        });
    }
}
