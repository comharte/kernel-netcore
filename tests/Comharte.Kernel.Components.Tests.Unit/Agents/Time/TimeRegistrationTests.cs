namespace Comharte.Kernel.Components.Tests.Unit.Agents.Time;

public class TimeRegistrationTests
{
    [Fact]
    public void AddTime_RegistersITimeService()
    {
        var services = new ServiceCollection().AddTime();
        Assert.NotNull(services.BuildServiceProvider().GetService<ITimeService>());
    }

    [Fact]
    public void AddTime_ReturnsSameServiceCollection()
    {
        var services = new ServiceCollection();
        Assert.Same(services, services.AddTime());
    }

    [Fact]
    public void AddTime_CalledTwice_ThrowsConfigurationException()
    {
        var services = new ServiceCollection().AddTime();
        Assert.Throws<ConfigurationException>(() => services.AddTime());
    }

    [Fact]
    public void AddTime_DefaultOptions_UsesSystemTimeProvider()
    {
        var service = new ServiceCollection().AddTime()
            .BuildServiceProvider()
            .GetRequiredService<ITimeService>();

        var before = DateTime.UtcNow;
        var result = service.SystemDate();
        var after = DateTime.UtcNow;

        Assert.InRange(result, before, after);
    }

    [Fact]
    public void AddTime_CustomTimeProvider_UsesProvidedTimeProvider()
    {
        var fixedTime = new DateTimeOffset(2024, 1, 15, 12, 0, 0, TimeSpan.Zero);
        var fakeProvider = new FakeTimeProvider(fixedTime);

        var service = new ServiceCollection()
            .AddTime(o => o.TimeProvider = fakeProvider)
            .BuildServiceProvider()
            .GetRequiredService<ITimeService>();

        Assert.Equal(fixedTime.UtcDateTime, service.SystemDate());
    }
}
