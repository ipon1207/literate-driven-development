using Lending.Domain.Reservations;
using Lending.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Lending.Api.Features.Reservations.ListReservations;

/// <inheritdoc cref="Handle" />
public sealed class ListReservationsEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static RouteHandlerBuilder Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/reservations", Handle);

    /// <summary>待っている予約を一覧する</summary>
    /// <remarks>先に予約した順に返す。終わった予約は含めない。</remarks>
    /// <param name="db">読み書きに使う接続。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <response code="200">待っている予約の一覧。</response>
    public static async Task<Ok<ReservationResponse[]>> Handle(
        LendingDbContext db,
        CancellationToken cancellation)
    {
        var reservations = await db.Reservations.AsNoTracking()
            .Include(reservation => reservation.Equipment)
            .Include(reservation => reservation.Member)
            .Where(reservation => reservation.Status == ReservationStatus.Waiting)
            .OrderBy(reservation => reservation.ReservedAt).ThenBy(reservation => reservation.Id)
            .ToListAsync(cancellation);
        return TypedResults.Ok(reservations.Select(ReservationResponse.From).ToArray());
    }
}
