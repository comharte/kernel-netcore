namespace Comharte.Kernel.Tests.Unit.Application.Orchestrators;

public class IdempotencyOptionsTests
{
    // ── DefaultCacheDuration ──────────────────────────────────────────────

    [Fact]
    public void DefaultCacheDuration_WhenNotSet_Is60Minutes()
    {
        var options = new IdempotencyOptions(_ => { });

        Assert.Equal(TimeSpan.FromMinutes(60), options.DefaultCacheDuration);
    }

    [Fact]
    public void SetDefaultCacheDuration_OverridesDefault()
    {
        var options = new IdempotencyOptions(o => o.SetDefaultCacheDuration(TimeSpan.FromHours(2)));

        Assert.Equal(TimeSpan.FromHours(2), options.DefaultCacheDuration);
    }

    // ── GetCacheDuration ──────────────────────────────────────────────────

    [Fact]
    public void GetCacheDuration_NoTypeRegistered_ReturnsDefaultCacheDuration()
    {
        var options = new IdempotencyOptions(o => o.SetDefaultCacheDuration(TimeSpan.FromHours(1)));

        var duration = options.GetCacheDuration<string>();

        Assert.Equal(TimeSpan.FromHours(1), duration);
    }

    [Fact]
    public void GetCacheDuration_TypeRegistered_ReturnsTypeDuration()
    {
        var options = new IdempotencyOptions(o => o.SetCacheDuration<string>(TimeSpan.FromMinutes(5)));

        var duration = options.GetCacheDuration<string>();

        Assert.Equal(TimeSpan.FromMinutes(5), duration);
    }

    [Fact]
    public void GetCacheDuration_DifferentType_ReturnsDefault()
    {
        var options = new IdempotencyOptions(o => o.SetCacheDuration<string>(TimeSpan.FromMinutes(5)));

        var duration = options.GetCacheDuration<int>();

        Assert.Equal(TimeSpan.FromMinutes(60), duration);
    }

    // ── Locked after construction ─────────────────────────────────────────

    [Fact]
    public void SetDefaultCacheDuration_AfterLocked_ThrowsInternalServiceException()
    {
        var options = new IdempotencyOptions(_ => { });

        Assert.Throws<InternalServiceException>(() => options.SetDefaultCacheDuration(TimeSpan.FromMinutes(1)));
    }

    [Fact]
    public void SetCacheDuration_AfterLocked_ThrowsInternalServiceException()
    {
        var options = new IdempotencyOptions(_ => { });

        Assert.Throws<InternalServiceException>(() => options.SetCacheDuration<string>(TimeSpan.FromMinutes(1)));
    }

    // ── Configure action is applied before lock ───────────────────────────

    [Fact]
    public void Constructor_ConfigureAction_CanSetMultipleTypes()
    {
        var options = new IdempotencyOptions(o =>
        {
            o.SetCacheDuration<string>(TimeSpan.FromMinutes(1));
            o.SetCacheDuration<int>(TimeSpan.FromMinutes(2));
        });

        Assert.Equal(TimeSpan.FromMinutes(1), options.GetCacheDuration<string>());
        Assert.Equal(TimeSpan.FromMinutes(2), options.GetCacheDuration<int>());
    }
}
