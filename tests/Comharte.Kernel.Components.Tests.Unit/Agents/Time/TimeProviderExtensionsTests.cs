namespace Comharte.Kernel.Components.Tests.Unit.Agents.Time;

public class TimeProviderExtensionsTests
{
    private static readonly DateTimeOffset FixedTime = new(2024, 6, 1, 9, 30, 0, TimeSpan.Zero);

    // ── SystemDate ─────────────────────────────────────────────────────────

    [Fact]
    public void SystemDate_ReturnsUtcDateTime()
    {
        var result = new FakeTimeProvider(FixedTime).SystemDate();
        Assert.Equal(FixedTime.UtcDateTime, result);
    }

    [Fact]
    public void SystemDate_ReturnsDateTimeKindUtc()
    {
        var result = new FakeTimeProvider(FixedTime).SystemDate();
        Assert.Equal(DateTimeKind.Utc, result.Kind);
    }

    // ── SystemDateOffset ───────────────────────────────────────────────────

    [Fact]
    public void SystemDateOffset_ReturnsGetUtcNow()
    {
        var result = new FakeTimeProvider(FixedTime).SystemDateOffset();
        Assert.Equal(FixedTime, result);
    }

    [Fact]
    public void SystemDateOffset_OffsetIsZero()
    {
        var result = new FakeTimeProvider(FixedTime).SystemDateOffset();
        Assert.Equal(TimeSpan.Zero, result.Offset);
    }
}
