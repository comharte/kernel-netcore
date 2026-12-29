using Comharte.Kernel.Components.Time;

namespace Comharte.Kernel.Tests.Unit.Application;

public class RequestVoidExecutionTests
{
    private static readonly ITimeService _time = new StubTimeService();

    private static RequestVoidExecution<TestCommand> Make(IRequestHandler<TestCommand>? handler = null)
        => new(handler ?? new NoOpHandler(), [], []);

    // ── HandleAsync ───────────────────────────────────────────────────────

    [Fact]
    public async Task HandleAsync_InvokesHandler_ReturnsSuccess()
    {
        var handler = new TrackingHandler();
        var execution = Make(handler);
        execution.SetRequest(new TestCommand("x"));

        var result = await execution.HandleAsync(CancellationToken.None);

        Assert.True(handler.Called);
        Assert.Same(EmptyResult.Success, result);
    }

    // ── SetRequest(object) ────────────────────────────────────────────────

    [Fact]
    public void SetRequest_WithTypedRequest_SetsRequest()
    {
        var execution = Make();
        execution.SetRequest((object)new TestCommand("x")); // no throw
    }

    [Fact]
    public void SetRequest_WithBinaryData_DeserializesAndSetsRequest()
    {
        var execution = Make();
        var payload = BinaryData.FromObjectAsJson(new TestCommand("from-binary"));

        execution.SetRequest((object)payload); // no throw
    }

    [Fact]
    public void SetRequest_WithUnsupportedType_ThrowsInvalidRequestException()
    {
        var execution = Make();

        Assert.Throws<InvalidRequestException>(() => execution.SetRequest((object)42));
    }

    [Fact]
    public void SetRequest_WithBinaryDataMissingFields_ThrowsInvalidRequestException()
    {
        var execution = Make();
        var payload = BinaryData.FromString("null");

        Assert.Throws<InvalidRequestException>(() => execution.SetRequest((object)payload));
    }

    [Fact]
    public async Task HandleAsync_HandlerThrows_ExceptionPropagates()
    {
        var handler = new ThrowingHandler();
        var execution = Make(handler);
        execution.SetRequest(new TestCommand("x"));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => execution.HandleAsync(CancellationToken.None));
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    public record TestCommand(string Value) : ICommand;

    private class NoOpHandler : IRequestHandler<TestCommand>
    {
        public Task HandleAsync(TestCommand request, CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private class ThrowingHandler : IRequestHandler<TestCommand>
    {
        public Task HandleAsync(TestCommand request, CancellationToken cancellationToken)
            => Task.FromException(new InvalidOperationException("handler failed"));
    }

    private class TrackingHandler : IRequestHandler<TestCommand>
    {
        public bool Called { get; private set; }
        public Task HandleAsync(TestCommand request, CancellationToken cancellationToken)
        {
            Called = true;
            return Task.CompletedTask;
        }
    }

    private sealed class StubTimeService : ITimeService
    {
        public DateTime SystemDate() => DateTime.UtcNow;
        public DateTimeOffset SystemDateOffset() => DateTimeOffset.UtcNow;
    }
}
