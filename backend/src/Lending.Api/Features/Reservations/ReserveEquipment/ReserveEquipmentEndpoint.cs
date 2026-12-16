using Lending.Domain.Reservations;
using Lending.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Lending.Api.Features.Reservations.ReserveEquipment;

/// <inheritdoc cref="Handle" />
public sealed class ReserveEquipmentEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static RouteHandlerBuilder Map(IEndpointRouteBuilder routes) =>
        routes.MapPost("/reservations", Handle)
            .ProducesProblem(StatusCodes.Status409Conflict);

    /// <summary>備品を予約する</summary>
    /// <remarks>すぐに借りられる備品は予約できない。</remarks>
    /// <param name="db">読み書きに使う接続。</param>
    /// <param name="clock">今日の日付を知るための時計。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <param name="request">予約する備品と待つ人。</param>
    /// <response code="201">受け付けた予約。</response>
    /// <response code="404">備品か利用者が見つからない。</response>
    /// <response code="409">すぐに借りられるなどの理由で予約できない。理由は detail に入る。</response>
    // request を最後に置く。OpenAPI の生成器は、最後の param を本文の説明に使うため。
    public static async Task<Results<Created<ReservationResponse>, NotFound>> Handle(
        LendingDbContext db,
        TimeProvider clock,
        CancellationToken cancellation,
        ReserveEquipmentRequest request)
    {
        Reservation? reservation = null;
        await db.ChangeEquipmentAsync(request.EquipmentId, async (equipment, situation) =>
        {
            if (await db.Members.FindAsync([request.MemberId], cancellation) is { } member)
            {
                reservation = Reservation.Reserve(equipment, member, situation, clock.GetUtcNow());
                db.Reservations.Add(reservation);
            }
        }, cancellation);
        return reservation is null
            ? TypedResults.NotFound()
            : TypedResults.Created($"/reservations/{reservation.Id}", ReservationResponse.From(reservation));
    }
}
