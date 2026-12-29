namespace Comharte.Kernel.Components.Tests.Unit.Agents.Threading;

public class SchedulerIntervalTests
{
    private static readonly TimeSpan Interval = TimeSpan.FromMilliseconds(500);

    // ── Constructor ────────────────────────────────────────────────────────

    [Fact]
    public void Constructor_BelowMinInterval_ThrowsArgumentOutOfRange()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new SchedulerInterval(TimeSpan.FromMilliseconds(SchedulerInterval.MIN_INTERVAL_MS - 1)));
    }

    [Fact]
    public void Constructor_AboveMaxInterval_ThrowsArgumentOutOfRange()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new SchedulerInterval(TimeSpan.FromMilliseconds(SchedulerInterval.MAX_INTERVAL_MS + 1)));
    }

    [Fact]
    public void Constructor_AtMinInterval_DoesNotThrow()
    {
        var ex = Record.Exception(() => new SchedulerInterval(SchedulerInterval.MIN_INTERVAL_MS));
        Assert.Null(ex);
    }

    [Fact]
    public void Constructor_AtMaxInterval_DoesNotThrow()
    {
        var ex = Record.Exception(() => new SchedulerInterval(SchedulerInterval.MAX_INTERVAL_MS));
        Assert.Null(ex);
    }

    // ── ActiveScheduling ───────────────────────────────────────────────────

    [Fact]
    public void ActiveScheduling_AlwaysTrue()
    {
        Assert.True(new SchedulerInterval(Interval).ActiveScheduling);
    }

    // ── GetNextDelay ───────────────────────────────────────────────────────

    [Fact]
    public void GetNextDelay_NoFailures_ReturnsInterval()
    {
        var scheduler = new SchedulerInterval(Interval);
        Assert.Equal(Interval, scheduler.GetNextDelay());
    }

    [Fact]
    public void GetNextDelay_AfterOneFailure_ReturnsIntervalPlusWeight()
    {
        // fib(1) = 1, so extra delay = 1 * weight
        var scheduler = new SchedulerInterval(Interval, exceptionDelayWeight: 1000);
        scheduler.DelayOnException(new Exception(), new CancellationToken(true));
        Assert.Equal(Interval + TimeSpan.FromMilliseconds(1000), scheduler.GetNextDelay());
    }

    [Fact]
    public void GetNextDelay_AfterTwoFailures_ReturnsFibonacciBackOff()
    {
        // fib(2) = 1, so extra delay = 1 * weight
        var scheduler = new SchedulerInterval(Interval, exceptionDelayWeight: 1000);
        scheduler.DelayOnException(new Exception(), new CancellationToken(true));
        scheduler.DelayOnException(new Exception(), new CancellationToken(true));
        Assert.Equal(Interval + TimeSpan.FromMilliseconds(1000), scheduler.GetNextDelay());
    }

    [Fact]
    public void GetNextDelay_AfterThreeFailures_ReturnsFibonacciBackOff()
    {
        // fib(3) = 2, so extra delay = 2 * weight
        var scheduler = new SchedulerInterval(Interval, exceptionDelayWeight: 1000);
        scheduler.DelayOnException(new Exception(), new CancellationToken(true));
        scheduler.DelayOnException(new Exception(), new CancellationToken(true));
        scheduler.DelayOnException(new Exception(), new CancellationToken(true));
        Assert.Equal(Interval + TimeSpan.FromMilliseconds(2000), scheduler.GetNextDelay());
    }

    [Fact]
    public void GetNextDelay_ManyFailures_CapsAtMaxExceptionDelay()
    {
        var scheduler = new SchedulerInterval(Interval);
        for (var i = 0; i < 30; i++)
            scheduler.DelayOnException(new Exception(), new CancellationToken(true));

        var delay = scheduler.GetNextDelay();
        Assert.Equal(Interval + TimeSpan.FromMilliseconds(SchedulerInterval.MAX_EXCEPTION_DELAY), delay);
    }

    // ── Delay / DelayOnException side effects ─────────────────────────────

    [Fact]
    public void DelayOnException_IncrementsConsecutiveFailures()
    {
        var scheduler = new SchedulerInterval(Interval);
        scheduler.DelayOnException(new Exception(), new CancellationToken(true));
        // After 1 failure GetNextDelay > Interval
        Assert.True(scheduler.GetNextDelay() > Interval);
    }

    [Fact]
    public void Delay_ResetsConsecutiveFailures()
    {
        var scheduler = new SchedulerInterval(Interval);
        scheduler.DelayOnException(new Exception(), new CancellationToken(true));
        scheduler.Delay(new CancellationToken(true));
        Assert.Equal(Interval, scheduler.GetNextDelay());
    }
}
