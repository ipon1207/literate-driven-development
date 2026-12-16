using Lending.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Lending.Api.Features.Maintenance.CompleteRepair;

/// <inheritdoc cref="Handle" />
public sealed class CompleteRepairEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static RouteHandlerBuilder Map(IEndpointRouteBuilder routes) =>
        routes.MapPost("/repairs/{id:guid}/completion", Handle)
            .ProducesProblem(StatusCodes.Status409Conflict);

    /// <summary>修理を終える</summary>
    /// <remarks>待っている人がいれば、その人だけが借りられる状態に戻る。</remarks>
    /// <param name="id">修理の識別子。</param>
    /// <param name="db">読み書きに使う接続。</param>
    /// <param name="clock">今日の日付を知るための時計。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <response code="204">修理を終えた。</response>
    /// <response code="404">修理が見つからない。</response>
    /// <response code="409">すでに終わっている修理。</response>
    public static async Task<Results<NoContent, NotFound>> Handle(
        Guid id,
        LendingDbContext db,
        TimeProvider clock,
        CancellationToken cancellation)
    {
        var target = db.Repairs.Where(repair => repair.Id == id);
        if (await target.Select(row => (Guid?)row.EquipmentId).SingleOrDefaultAsync(cancellation) is not { } equipmentId)
        {
            return TypedResults.NotFound();
        }

        await db.ChangeEquipmentAsync(
            equipmentId, async (_, _) => (await target.SingleAsync(cancellation)).Complete(clock.Today()), cancellation);
        return TypedResults.NoContent();
    }
}
