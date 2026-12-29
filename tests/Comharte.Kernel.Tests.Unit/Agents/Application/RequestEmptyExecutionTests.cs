using Comharte.Kernel.Components.Time;

namespace Comharte.Kernel.Tests.Unit.Application;

public class RequestEmptyExecutionTests
{
    // ── ExecutionDate ─────────────────────────────────────────────────────

    [Fact]
    public void ExecutionDate_ReturnsTimeServiceSystemDate()
    {
        var expected = new DateTime(2026, 6, 1, 12, 0, 0);
        var execution = new RequestEmptyExecution(new StubTimeService(expected));

        Assert.Equal(expected, execution.ExecutionDate);
    }

    // ── Pipeline no-ops ───────────────────────────────────────────────────

    [Fact]
    public async Task AuthorizeAsync_CompletesSuccessfully()
    {
        var execution = new RequestEmptyExecution(new StubTimeService(DateTime.UtcNow));

        await execution.AuthorizeAsync(CancellationToken.None); // no throw
    }

    [Fact]
    public async Task ValidateAsync_CompletesSuccessfully()
    {
        var execution = new RequestEmptyExecution(new StubTimeService(DateTime.UtcNow));

        await execution.ValidateAsync(CancellationToken.None); // no throw
    }

    [Fact]
    public async Task HandleAsync_ReturnsEmptyResultSuccess()
    {
        var execution = new RequestEmptyExecution(new StubTimeService(DateTime.UtcNow));

        var result = await execution.HandleAsync(CancellationToken.None);

        Assert.NotNull(result);
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    private sealed class StubTimeService(DateTime date) : ITimeService
    {
        public DateTime SystemDate() => date;
        public DateTimeOffset SystemDateOffset() => date;
    }
}
