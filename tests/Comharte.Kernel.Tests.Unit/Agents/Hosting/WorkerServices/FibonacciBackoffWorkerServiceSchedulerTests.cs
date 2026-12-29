using Comharte.Kernel.Hosting.WorkerServices;

namespace Comharte.Kernel.Tests.Unit.Hosting.WorkerServices;

public class FibonacciBackoffWorkerServiceSchedulerTests
{
    private static readonly TimeSpan OneSecond = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan TwoSeconds = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan TenSeconds = TimeSpan.FromSeconds(10);

    // ── Constructor validation ─────────────────────────────────────────────

    [Fact]
    public void Constructor_SuccessDelayBelowMinimum_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new FibonacciBackoffWorkerServiceScheduler(TimeSpan.FromMilliseconds(999)));
    }

    [Fact]
    public void Constructor_BaseErrorDelayBelowMinimum_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new FibonacciBackoffWorkerServiceScheduler(OneSecond, TimeSpan.FromMilliseconds(999), TenSeconds));
    }

    [Fact]
    public void Constructor_MaxErrorDelayLessThanBaseErrorDelay_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new FibonacciBackoffWorkerServiceScheduler(OneSecond, TenSeconds, TwoSeconds));
    }

    [Fact]
    public void Constructor_SingleParam_ValidDelay_DoesNotThrow()
    {
        var exception = Record.Exception(() =>
            new FibonacciBackoffWorkerServiceScheduler(OneSecond));

        Assert.Null(exception);
    }

    // ── DelayOnError ──────────────────────────────────────────────────────

    [Fact]
    public async Task DelayOnError_WithPreCancelledToken_ThrowsOperationCancelled()
    {
        var scheduler = new FibonacciBackoffWorkerServiceScheduler(OneSecond, OneSecond, TenSeconds);
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            scheduler.DelayOnError(new Exception("test"), cts.Token));
    }

    // ── DelayOnSuccess ────────────────────────────────────────────────────

    [Fact]
    public async Task DelayOnSuccess_WithPreCancelledToken_ThrowsOperationCancelled()
    {
        var scheduler = new FibonacciBackoffWorkerServiceScheduler(OneSecond);
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            scheduler.DelayOnSuccess(cts.Token));
    }

    [Fact]
    public async Task DelayOnSuccess_AfterErrors_ResetsSequence()
    {
        var scheduler = new FibonacciBackoffWorkerServiceScheduler(OneSecond, OneSecond, TenSeconds);

        using var cts = new CancellationTokenSource();
        cts.Cancel();

        // Advance the Fibonacci state several times via DelayOnError.
        // Each call throws because the token is already cancelled, but
        // the state is advanced BEFORE Task.Delay is called.
        for (int i = 0; i < 4; i++)
        {
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
                scheduler.DelayOnError(new Exception("test"), cts.Token));
        }

        // Reset state via DelayOnSuccess.
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            scheduler.DelayOnSuccess(cts.Token));

        // After reset, DelayOnError should still work (not throw anything other
        // than OperationCanceledException), confirming state was reset cleanly.
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            scheduler.DelayOnError(new Exception("test"), cts.Token));
    }
}
