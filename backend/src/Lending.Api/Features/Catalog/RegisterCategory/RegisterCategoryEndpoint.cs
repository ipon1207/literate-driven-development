using Lending.Domain.Catalog;
using Lending.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Lending.Api.Features.Catalog.RegisterCategory;

/// <inheritdoc cref="Handle" />
public sealed class RegisterCategoryEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static RouteHandlerBuilder Map(IEndpointRouteBuilder routes) =>
        routes.MapPost("/categories", Handle)
            .ProducesProblem(StatusCodes.Status409Conflict);

    /// <summary>分類を登録する</summary>
    /// <param name="db">読み書きに使う接続。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <param name="request">登録する分類。</param>
    /// <response code="201">登録した分類。</response>
    /// <response code="409">名前が空か長すぎる。理由は detail に入る。</response>
    // request を最後に置く。OpenAPI の生成器は、最後の param を本文の説明に使うため。
    public static async Task<Created<CategoryResponse>> Handle(
        LendingDbContext db,
        CancellationToken cancellation,
        RegisterCategoryRequest request)
    {
        var category = Category.Register(request.Name);
        db.Categories.Add(category);
        await db.SaveChangesAsync(cancellation);
        return TypedResults.Created($"/categories/{category.Id}", CategoryResponse.From(category));
    }
}
