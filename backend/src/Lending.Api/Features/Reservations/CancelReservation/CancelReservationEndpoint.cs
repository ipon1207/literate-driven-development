using Lending.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Lending.Api.Features.Reservations.CancelReservation;

/// <inheritdoc cref="Handle" />
public sealed class CancelReservationEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static RouteHandlerBuilder Map(IEndpointRouteBuilder routes) =>
        routes.MapPost("/reservations/{id:guid}/cancellation", Handle)
            .ProducesProblem(StatusCodes.Status409Conflict);

    /// <summary>予約を取り消す</summary>
    /// <param name="id">予約の識別子。</param>
    /// <param name="db">読み書きに使う接続。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <response code="204">取り消した。</response>
    /// <response code="404">予約が見つからない。</response>
    /// <response code="409">すでに借りたか、取り消した予約。</response>
    public static async Task<Results<NoContent, NotFound>> Handle(
        Guid id,
        LendingDbContext db,
        CancellationToken cancellation)
    {
        var target = db.Reservations.Where(reservation => reservation.Id == id);
        if (await target.Select(row => (Guid?)row.EquipmentId).SingleOrDefaultAsync(cancellation) is not { } equipmentId)
        {
            return TypedResults.NotFound();
        }

        await db.ChangeEquipmentAsync(
            equipmentId, async (_, _) => (await target.SingleAsync(cancellation)).Cancel(), cancellation);
        return TypedResults.NoContent();
    }
}
