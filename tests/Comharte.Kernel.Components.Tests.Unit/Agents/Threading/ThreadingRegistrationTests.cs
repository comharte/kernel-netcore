namespace Comharte.Kernel.Components.Tests.Unit.Agents.Threading;

public class ThreadingRegistrationTests
{
    [Fact]
    public void AddThreading_RegistersITaskHandlerFactory()
    {
        var services = new ServiceCollection()
            .AddLogging()
            .AddSingleton<IHostApplicationLifetime, FakeHostApplicationLifetime>()
            .AddThreading();

        Assert.NotNull(services.BuildServiceProvider().GetService<ITaskHandlerFactory>());
    }

    [Fact]
    public void AddThreading_ReturnsSameServiceCollection()
    {
        var services = new ServiceCollection()
            .AddLogging()
            .AddSingleton<IHostApplicationLifetime, FakeHostApplicationLifetime>();

        Assert.Same(services, services.AddThreading());
    }

    [Fact]
    public void AddThreading_CalledTwice_ThrowsConfigurationException()
    {
        var services = new ServiceCollection()
            .AddLogging()
            .AddSingleton<IHostApplicationLifetime, FakeHostApplicationLifetime>()
            .AddThreading();

        Assert.Throws<ConfigurationException>(() => services.AddThreading());
    }

    private sealed class FakeHostApplicationLifetime : IHostApplicationLifetime
    {
        public CancellationToken ApplicationStarted => CancellationToken.None;
        public CancellationToken ApplicationStopping => CancellationToken.None;
        public CancellationToken ApplicationStopped => CancellationToken.None;
        public void StopApplication() { }
    }
}
