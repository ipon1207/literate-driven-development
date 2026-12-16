using Lending.Domain;
using Lending.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Lending.Api;

/// <summary>備品を登録するときに送る内容。</summary>
public sealed record RegisterEquipmentRequest
{
    /// <summary>備品の名前。</summary>
    /// <example>プロジェクター</example>
    public required string Name { get; init; }
}

/// <summary>画面に返す備品の情報。</summary>
public sealed record EquipmentResponse
{
    /// <summary>備品を一意に識別する値。</summary>
    public required Guid Id { get; init; }

    /// <summary>備品の名前。</summary>
    /// <example>プロジェクター</example>
    public required string Name { get; init; }

    /// <summary>今、借りられるかどうか。</summary>
    public required bool IsAvailable { get; init; }
}

/// <summary>備品の API。</summary>
public static class EquipmentEndpoints
{
    /// <summary>備品のエンドポイントを登録する。</summary>
    /// <param name="routes">登録先。</param>
    /// <returns>登録したエンドポイントのまとまり。</returns>
    public static RouteGroupBuilder MapEquipment(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/equipment").WithTags("備品");
        group.MapGet("/", List).WithName("listEquipment");
        group.MapPost("/", Register).WithName("registerEquipment")
            .ProducesProblem(StatusCodes.Status409Conflict);
        return group;
    }

    /// <summary>備品を一覧する</summary>
    /// <remarks>貸出中の備品も含め、名前順に返す。</remarks>
    /// <param name="store">備品の保存先。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <response code="200">備品の一覧。</response>
    public static async Task<Ok<EquipmentResponse[]>> List(
        [FromServices] LendingStore store, CancellationToken cancellation)
    {
        var rows = await store.ListEquipmentAsync(cancellation);
        return TypedResults.Ok(rows.Select(row => ToResponse(row.Equipment, row.IsAvailable)).ToArray());
    }

    /// <summary>備品を登録する</summary>
    /// <remarks>同じ品が複数あるときは、1点ずつ登録する。</remarks>
    /// <param name="store">備品の保存先。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <param name="request">登録する備品。</param>
    /// <response code="201">登録した備品。</response>
    /// <response code="409">名前が空か長すぎる。理由は detail に入る。</response>
    // request を最後に置く。OpenAPI の生成器は、最後の param を本文の説明に使うため。
    public static async Task<Created<EquipmentResponse>> Register(
        [FromServices] LendingStore store, CancellationToken cancellation, RegisterEquipmentRequest request)
    {
        var equipment = Equipment.Register(request.Name);
        store.Add(equipment);
        await store.SaveAsync(cancellation);
        return TypedResults.Created($"/equipment/{equipment.Id}", ToResponse(equipment, isAvailable: true));
    }

    private static EquipmentResponse ToResponse(Equipment equipment, bool isAvailable) =>
        new() { Id = equipment.Id, Name = equipment.Name, IsAvailable = isAvailable };
}
