using Lending.Domain.Members;
using Lending.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Lending.Api.Features.Members.RegisterMember;

/// <inheritdoc cref="Handle" />
public sealed class RegisterMemberEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static RouteHandlerBuilder Map(IEndpointRouteBuilder routes) =>
        routes.MapPost("/members", Handle)
            .ProducesProblem(StatusCodes.Status409Conflict);

    /// <summary>利用者を登録する</summary>
    /// <param name="db">読み書きに使う接続。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <param name="request">登録する利用者。</param>
    /// <response code="201">登録した利用者。</response>
    /// <response code="409">名前が空か長すぎる。理由は detail に入る。</response>
    // request を最後に置く。OpenAPI の生成器は、最後の param を本文の説明に使うため。
    public static async Task<Created<MemberResponse>> Handle(
        LendingDbContext db,
        CancellationToken cancellation,
        RegisterMemberRequest request)
    {
        var member = Member.Register(request.Name);
        db.Members.Add(member);
        await db.SaveChangesAsync(cancellation);
        return TypedResults.Created($"/members/{member.Id}", MemberResponse.From(member));
    }
}
