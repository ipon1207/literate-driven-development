using Lending.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Lending.Api.Features.Catalog.ListEquipment;

/// <inheritdoc cref="Handle" />
public sealed class ListEquipmentEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static RouteHandlerBuilder Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/equipment", Handle);

    /// <summary>備品を一覧する</summary>
    /// <remarks>借りられない備品も含め、名前順に返す。</remarks>
    /// <param name="db">読み書きに使う接続。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <response code="200">備品の一覧。</response>
    public static async Task<Ok<EquipmentResponse[]>> Handle(
        LendingDbContext db,
        CancellationToken cancellation)
    {
        var equipment = await db.Equipment.AsNoTracking()
            .Include(item => item.Category)
            .OrderBy(item => item.Name).ThenBy(item => item.Id)
            .ToListAsync(cancellation);
        var situations = await db.FindSituationsAsync(cancellation, [.. equipment.Select(item => item.Id)]);
        return TypedResults.Ok(equipment.Select(item => EquipmentResponse.From(item, situations[item.Id])).ToArray());
    }
}
