using Lending.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Lending.Api.Features.Members.ListMembers;

/// <inheritdoc cref="Handle" />
public sealed class ListMembersEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static RouteHandlerBuilder Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/members", Handle);

    /// <summary>利用者を一覧する</summary>
    /// <remarks>名前順に返す。</remarks>
    /// <param name="db">読み書きに使う接続。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <response code="200">利用者の一覧。</response>
    public static async Task<Ok<MemberResponse[]>> Handle(
        LendingDbContext db,
        CancellationToken cancellation)
    {
        var members = await db.Members.AsNoTracking()
            .OrderBy(member => member.Name).ThenBy(member => member.Id)
            .ToListAsync(cancellation);
        return TypedResults.Ok(members.Select(MemberResponse.From).ToArray());
    }
}
