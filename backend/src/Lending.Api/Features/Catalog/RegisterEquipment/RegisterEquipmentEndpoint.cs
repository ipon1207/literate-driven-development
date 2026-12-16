using Lending.Domain.Catalog;
using Lending.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Lending.Api.Features.Catalog.RegisterEquipment;

/// <inheritdoc cref="Handle" />
public sealed class RegisterEquipmentEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static RouteHandlerBuilder Map(IEndpointRouteBuilder routes) =>
        routes.MapPost("/equipment", Handle)
            .ProducesProblem(StatusCodes.Status409Conflict);

    /// <summary>備品を登録する</summary>
    /// <remarks>同じ品が複数あるときは、1点ずつ登録する。</remarks>
    /// <param name="db">読み書きに使う接続。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <param name="request">登録する備品。</param>
    /// <response code="201">登録した備品。</response>
    /// <response code="404">分類が見つからない。</response>
    /// <response code="409">名前が空か長すぎる。理由は detail に入る。</response>
    // request を最後に置く。OpenAPI の生成器は、最後の param を本文の説明に使うため。
    public static async Task<Results<Created<EquipmentResponse>, NotFound>> Handle(
        LendingDbContext db,
        CancellationToken cancellation,
        RegisterEquipmentRequest request)
    {
        if (await db.Categories.FindAsync([request.CategoryId], cancellation) is not { } category)
        {
            return TypedResults.NotFound();
        }

        var equipment = Equipment.Register(request.Name, category);
        db.Equipment.Add(equipment);
        await db.SaveChangesAsync(cancellation);
        var situation = new EquipmentSituation(BorrowerId: null, IsUnderRepair: false, WaitingMemberIds: []);
        return TypedResults.Created($"/equipment/{equipment.Id}", EquipmentResponse.From(equipment, situation));
    }
}
