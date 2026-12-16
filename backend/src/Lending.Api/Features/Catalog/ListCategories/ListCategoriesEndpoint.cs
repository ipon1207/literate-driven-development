using Lending.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Lending.Api.Features.Catalog.ListCategories;

/// <inheritdoc cref="Handle" />
public sealed class ListCategoriesEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static RouteHandlerBuilder Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/categories", Handle);

    /// <summary>分類を一覧する</summary>
    /// <remarks>名前順に返す。</remarks>
    /// <param name="db">読み書きに使う接続。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <response code="200">分類の一覧。</response>
    public static async Task<Ok<CategoryResponse[]>> Handle(
        LendingDbContext db,
        CancellationToken cancellation)
    {
        var categories = await db.Categories.AsNoTracking()
            .OrderBy(category => category.Name)
            .ToListAsync(cancellation);
        return TypedResults.Ok(categories.Select(CategoryResponse.From).ToArray());
    }
}
