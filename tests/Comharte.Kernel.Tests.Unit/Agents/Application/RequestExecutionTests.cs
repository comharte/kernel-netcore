using Comharte.Kernel.Components.Time;

namespace Comharte.Kernel.Tests.Unit.Application;

public class RequestExecutionTests
{
    private static RequestExecution<TestQuery, TestQueryResult> Make(IRequestHandler<TestQuery, TestQueryResult>? handler = null)
        => new(handler ?? new StubHandler(new TestQueryResult()), [], []);

    [Fact]
    public async Task HandleAsync_InvokesHandler_ReturnsResult()
    {
        var expected = new TestQueryResult();
        var execution = Make(new StubHandler(expected));
        execution.SetRequest(new TestQuery());

        var result = await execution.HandleAsync(CancellationToken.None);

        Assert.Same(expected, result);
    }

    [Fact]
    public void SetRequest_ThenHandle_UsesSetRequest()
    {
        TestQuery? received = null;
        var handler = new CapturingHandler(q => received = q);
        var execution = Make(handler);
        var query = new TestQuery();
        execution.SetRequest(query);

        execution.HandleAsync(CancellationToken.None);

        Assert.Same(query, received);
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    public record TestQuery : IQuery<TestQueryResult>;
    public record TestQueryResult : IQueryResult;

    private class StubHandler(TestQueryResult result) : IRequestHandler<TestQuery, TestQueryResult>
    {
        public Task<TestQueryResult> HandleAsync(TestQuery request, CancellationToken cancellationToken)
            => Task.FromResult(result);
    }

    private class CapturingHandler(Action<TestQuery> capture) : IRequestHandler<TestQuery, TestQueryResult>
    {
        public Task<TestQueryResult> HandleAsync(TestQuery request, CancellationToken cancellationToken)
        {
            capture(request);
            return Task.FromResult(new TestQueryResult());
        }
    }

    private sealed class StubTimeService : ITimeService
    {
        public DateTime SystemDate() => DateTime.UtcNow;
        public DateTimeOffset SystemDateOffset() => DateTimeOffset.UtcNow;
    }
}
