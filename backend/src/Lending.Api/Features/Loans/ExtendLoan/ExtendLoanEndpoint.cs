using Lending.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Lending.Api.Features.Loans.ExtendLoan;

/// <inheritdoc cref="Handle" />
public sealed class ExtendLoanEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static RouteHandlerBuilder Map(IEndpointRouteBuilder routes) =>
        routes.MapPost("/loans/{id:guid}/extension", Handle)
            .ProducesProblem(StatusCodes.Status409Conflict);

    /// <summary>返却期限を延長する</summary>
    /// <remarks>延長できるかどうかは、貸出の情報に含まれている。</remarks>
    /// <param name="id">貸出の識別子。</param>
    /// <param name="db">読み書きに使う接続。</param>
    /// <param name="clock">今日の日付を知るための時計。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <response code="200">変更後の貸出。</response>
    /// <response code="404">貸出が見つからない。</response>
    /// <response code="409">業務ルールにより延長できない。理由は detail に入る。</response>
    public static async Task<Results<Ok<LoanResponse>, NotFound>> Handle(
        Guid id,
        LendingDbContext db,
        TimeProvider clock,
        CancellationToken cancellation)
    {
        var target = db.Loans.Where(loan => loan.Id == id);
        if (await target.Select(loan => (Guid?)loan.EquipmentId).SingleOrDefaultAsync(cancellation) is not { } equipmentId)
        {
            return TypedResults.NotFound();
        }

        var today = clock.Today();
        await db.ChangeEquipmentAsync(equipmentId, async (_, situation) =>
        {
            var loan = await target.SingleAsync(cancellation);
            loan.Extend(today, isAwaited: situation.WaitingMemberIds.Count > 0);
        }, cancellation);
        return TypedResults.Ok((await LoanResponse.LoadAsync(db, target, today, cancellation)).Single());
    }
}
