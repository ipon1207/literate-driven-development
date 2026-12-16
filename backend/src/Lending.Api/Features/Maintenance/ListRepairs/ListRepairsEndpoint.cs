using Lending.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Lending.Api.Features.Maintenance.ListRepairs;

/// <inheritdoc cref="Handle" />
public sealed class ListRepairsEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static RouteHandlerBuilder Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/repairs", Handle);

    /// <summary>修理中の備品を一覧する</summary>
    /// <remarks>修理に出した日の古い順に返す。終わった修理は含めない。</remarks>
    /// <param name="db">読み書きに使う接続。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <response code="200">修理中の一覧。</response>
    public static async Task<Ok<RepairResponse[]>> Handle(
        LendingDbContext db,
        CancellationToken cancellation)
    {
        var repairs = await db.Repairs.AsNoTracking()
            .Include(repair => repair.Equipment)
            .Where(repair => repair.CompletedOn == null)
            .OrderBy(repair => repair.StartedOn).ThenBy(repair => repair.Id)
            .ToListAsync(cancellation);
        return TypedResults.Ok(repairs.Select(RepairResponse.From).ToArray());
    }
}
