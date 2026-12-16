using Microsoft.AspNetCore.Http;

namespace Lending.Api.Tests;

public class RuleViolationHandlerTests
{
    [Fact]
    public async Task 業務ルール以外の例外は引き受けず不具合として扱わせる()
    {
        var handler = new RuleViolationHandler(problems: null!);
        Assert.False(await handler.TryHandleAsync(new DefaultHttpContext(), new InvalidOperationException(), default));
    }
}
