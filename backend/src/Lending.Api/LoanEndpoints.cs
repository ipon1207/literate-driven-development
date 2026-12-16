using Lending.Domain;
using Lending.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Lending.Api;

/// <summary>貸出の API。</summary>
/// <remarks>
/// ハンドラーをラムダ式ではなく名前付きメソッドにしているのは、
/// XML コメントを書ける場所を確保し、OpenAPI と Scalar に説明を届けるため。
/// </remarks>
public static class LoanEndpoints
{
    /// <summary>貸出のエンドポイントを登録する。</summary>
    /// <param name="routes">登録先。</param>
    /// <returns>登録したエンドポイントのまとまり。</returns>
    public static RouteGroupBuilder MapLoans(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/loans").WithTags("貸出");
        group.MapGet("/", List).WithName("listLoans");
        group.MapPost("/", Borrow).WithName("borrowEquipment")
            .ProducesProblem(StatusCodes.Status409Conflict);
        group.MapPost("/{id:guid}/extension", Extend).WithName("extendLoan")
            .ProducesProblem(StatusCodes.Status409Conflict);
        group.MapPost("/{id:guid}/return", Return).WithName("returnLoan")
            .ProducesProblem(StatusCodes.Status409Conflict);
        return group;
    }

    /// <summary>貸出を一覧する</summary>
    /// <remarks>返却済みも含め、返却期限の近い順に返す。</remarks>
    /// <param name="store">貸出の保存先。</param>
    /// <param name="clock">今日の日付を知るための時計。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <response code="200">貸出の一覧。</response>
    public static async Task<Ok<LoanResponse[]>> List(
        [FromServices] LendingStore store, [FromServices] TimeProvider clock, CancellationToken cancellation)
    {
        var today = Today(clock);
        var loans = await store.ListLoansAsync(cancellation);
        return TypedResults.Ok(loans.Select(loan => LoanResponse.From(loan, today)).ToArray());
    }

    /// <summary>備品を借りる</summary>
    /// <remarks>返却期限はサーバーが決め、dueOn で返す。</remarks>
    /// <param name="store">貸出の保存先。</param>
    /// <param name="clock">今日の日付を知るための時計。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <param name="request">借りる備品と借りる人。</param>
    /// <response code="201">作成した貸出。</response>
    /// <response code="404">備品が見つからない。</response>
    /// <response code="409">備品が貸出中などの理由で借りられない。理由は detail に入る。</response>
    // request を最後に置く。OpenAPI の生成器は、最後の param を本文の説明に使うため。
    public static async Task<Results<Created<LoanResponse>, NotFound>> Borrow(
        [FromServices] LendingStore store,
        [FromServices] TimeProvider clock,
        CancellationToken cancellation,
        BorrowRequest request)
    {
        if (await store.FindEquipmentAsync(request.EquipmentId, cancellation) is not { } equipment)
        {
            return TypedResults.NotFound();
        }

        var today = Today(clock);
        var loan = Loan.Borrow(equipment, request.Borrower, today);
        store.Add(loan);
        await store.SaveAsync(cancellation);
        return TypedResults.Created($"/loans/{loan.Id}", LoanResponse.From(loan, today));
    }

    /// <summary>返却期限を延長する</summary>
    /// <remarks>延長できるかどうかは、事前に canExtend で確かめられる。</remarks>
    /// <param name="id">延長する貸出の識別子。</param>
    /// <param name="store">貸出の保存先。</param>
    /// <param name="clock">今日の日付を知るための時計。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <response code="200">延長後の貸出。</response>
    /// <response code="404">貸出が見つからない。</response>
    /// <response code="409">業務ルールにより延長できない。理由は detail に入る。</response>
    public static Task<Results<Ok<LoanResponse>, NotFound>> Extend(
        Guid id,
        [FromServices] LendingStore store,
        [FromServices] TimeProvider clock,
        CancellationToken cancellation) =>
        Change(id, store, clock, cancellation, (loan, today) => loan.Extend(today));

    /// <summary>備品を返す</summary>
    /// <remarks>期限を過ぎていても返却できる。</remarks>
    /// <param name="id">返却する貸出の識別子。</param>
    /// <param name="store">貸出の保存先。</param>
    /// <param name="clock">今日の日付を知るための時計。</param>
    /// <param name="cancellation">中断の通知。</param>
    /// <response code="200">返却後の貸出。</response>
    /// <response code="404">貸出が見つからない。</response>
    /// <response code="409">すでに返却済みか、ほかの操作と重なった。</response>
    public static Task<Results<Ok<LoanResponse>, NotFound>> Return(
        Guid id,
        [FromServices] LendingStore store,
        [FromServices] TimeProvider clock,
        CancellationToken cancellation) =>
        Change(id, store, clock, cancellation, (loan, today) => loan.Return(today));

    private static async Task<Results<Ok<LoanResponse>, NotFound>> Change(
        Guid id,
        LendingStore store,
        TimeProvider clock,
        CancellationToken cancellation,
        Action<Loan, DateOnly> change)
    {
        if (await store.FindLoanAsync(id, cancellation) is not { } loan)
        {
            return TypedResults.NotFound();
        }

        var today = Today(clock);
        change(loan, today);
        await store.SaveAsync(cancellation);
        return TypedResults.Ok(LoanResponse.From(loan, today));
    }

    private static DateOnly Today(TimeProvider clock) => DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
}
