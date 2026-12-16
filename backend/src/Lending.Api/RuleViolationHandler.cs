using Lending.Domain;
using Microsoft.AspNetCore.Diagnostics;

namespace Lending.Api;

/// <summary><see cref="RuleViolationException"/> だけを 409 の ProblemDetails に変換する。</summary>
/// <param name="problems">応答の書き出し役。</param>
public sealed class RuleViolationHandler(IProblemDetailsService problems) : IExceptionHandler
{
    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not RuleViolationException)
        {
            return false;
        }

        httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
        return await problems.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = { Title = "業務ルールにより受け付けられません", Detail = exception.Message },
        });
    }
}
