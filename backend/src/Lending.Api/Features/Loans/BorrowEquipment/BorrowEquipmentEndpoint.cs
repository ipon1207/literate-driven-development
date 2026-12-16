using Lending.Domain.Loans;
using Lending.Domain.Reservations;
using Lending.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Lending.Api.Features.Loans.BorrowEquipment;

/// <inheritdoc cref="Handle" />
public sealed class BorrowEquipmentEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static RouteHandlerBuilder Map(IEndpointRouteBuilder routes) =>
        routes.MapPost("/loans", Handle)
            .ProducesProblem(StatusCodes.Status409Conflict);

    /// <summary>備品を借りる</summary>
    /// <remarks>返却期限はサーバーが決め、応答の期限に入れて返す。予約して待っていた人が借りると、その予約は完了になる。</remarks>
    /// <param name="db">読み書きに使う接続。</param>
    /// <param name="clock">今日の日付を知るための時計。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <param name="request">借りる備品と借りる人。</param>
    /// <response code="201">作成した貸出。</response>
    /// <response code="404">備品か利用者が見つからない。</response>
    /// <response code="409">備品か借りる人の事情で借りられない。理由は detail に入る。</response>
    // request を最後に置く。OpenAPI の生成器は、最後の param を本文の説明に使うため。
    public static async Task<Results<Created<LoanResponse>, NotFound>> Handle(
        LendingDbContext db,
        TimeProvider clock,
        CancellationToken cancellation,
        BorrowEquipmentRequest request)
    {
        var today = clock.Today();
        Loan? loan = null;
        await db.ChangeEquipmentAsync(request.EquipmentId, async (equipment, situation) =>
        {
            if (await db.LockMemberAsync(request.MemberId, cancellation) is not { } member)
            {
                return;
            }

            var openLoans = await db.Loans
                .Where(other => other.MemberId == member.Id && other.ReturnedOn == null)
                .ToListAsync(cancellation);
            var hasOverdue = openLoans.Any(other => other.StatusOn(today) == LoanStatus.Overdue);
            loan = Loan.Borrow(equipment, member, new BorrowingFacts(situation, openLoans.Count, hasOverdue), today);
            db.Loans.Add(loan);

            var reservation = await db.Reservations.SingleOrDefaultAsync(
                waiting => waiting.EquipmentId == equipment.Id
                    && waiting.MemberId == member.Id
                    && waiting.Status == ReservationStatus.Waiting,
                cancellation);
            reservation?.Fulfill();
        }, cancellation);
        if (loan is null)
        {
            return TypedResults.NotFound();
        }

        var response = await LoanResponse.LoadAsync(db, db.Loans.Where(row => row.Id == loan.Id), today, cancellation);
        return TypedResults.Created($"/loans/{loan.Id}", response.Single());
    }
}
