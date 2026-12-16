using Lending.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Lending.Api.Features.Loans.ListLoans;

/// <inheritdoc cref="Handle" />
public sealed class ListLoansEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static RouteHandlerBuilder Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/loans", Handle);

    /// <summary>貸出を一覧する</summary>
    /// <remarks>返却済みも含め、返却期限の近い順に返す。</remarks>
    /// <param name="db">読み書きに使う接続。</param>
    /// <param name="clock">今日の日付を知るための時計。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <response code="200">貸出の一覧。</response>
    public static async Task<Ok<LoanResponse[]>> Handle(
        LendingDbContext db,
        TimeProvider clock,
        CancellationToken cancellation)
    {
        return TypedResults.Ok(await LoanResponse.LoadAsync(db, db.Loans, clock.Today(), cancellation));
    }
}
