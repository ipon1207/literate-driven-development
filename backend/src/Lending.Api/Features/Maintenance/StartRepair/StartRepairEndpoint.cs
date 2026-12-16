using Lending.Domain.Maintenance;
using Lending.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Lending.Api.Features.Maintenance.StartRepair;

/// <inheritdoc cref="Handle" />
public sealed class StartRepairEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static RouteHandlerBuilder Map(IEndpointRouteBuilder routes) =>
        routes.MapPost("/repairs", Handle)
            .ProducesProblem(StatusCodes.Status409Conflict);

    /// <summary>備品を修理に出す</summary>
    /// <remarks>修理が終わるまで、その備品は借りられない。</remarks>
    /// <param name="db">読み書きに使う接続。</param>
    /// <param name="clock">今日の日付を知るための時計。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <param name="request">修理する備品と症状。</param>
    /// <response code="201">始まった修理。</response>
    /// <response code="404">備品が見つからない。</response>
    /// <response code="409">貸出中などの理由で修理に出せない。理由は detail に入る。</response>
    // request を最後に置く。OpenAPI の生成器は、最後の param を本文の説明に使うため。
    public static async Task<Results<Created<RepairResponse>, NotFound>> Handle(
        LendingDbContext db,
        TimeProvider clock,
        CancellationToken cancellation,
        StartRepairRequest request)
    {
        Repair? repair = null;
        await db.ChangeEquipmentAsync(request.EquipmentId, (equipment, situation) =>
        {
            repair = Repair.Start(equipment, request.Symptom, situation, clock.Today());
            db.Repairs.Add(repair);
            return Task.CompletedTask;
        }, cancellation);
        return repair is null
            ? TypedResults.NotFound()
            : TypedResults.Created($"/repairs/{repair.Id}", RepairResponse.From(repair));
    }
}
