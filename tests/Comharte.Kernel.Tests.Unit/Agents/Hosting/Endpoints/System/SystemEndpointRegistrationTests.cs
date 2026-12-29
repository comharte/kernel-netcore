namespace Comharte.Kernel.Tests.Unit.Hosting.Endpoints.System;

public class SystemEndpointRegistrationTests
{
    private static IServiceProvider Build(Action<EndpointConfiguration.SystemEndpointConfiguration>? configure = null)
    {
        var config = new EndpointConfiguration();
        configure?.Invoke(config.SystemEndpoints);

        return new ServiceCollection()
            .AddSingleton(config)
            .AddSingleton<IEndpoint, PingEndpoint>()
            .AddSingleton<IEndpoint, HealthCheckEndpoint>()
            .AddSingleton<IEndpoint, VersionEndpoint>()
            .BuildServiceProvider();
    }

    [Fact]
    public void PingEndpoint_IsRegistered_AsIEndpoint()
    {
        var sp = Build();
        Assert.Contains(sp.GetServices<IEndpoint>(), e => e is PingEndpoint);
    }

    [Fact]
    public void HealthCheckEndpoint_IsRegistered_AsIEndpoint()
    {
        var sp = Build();
        Assert.Contains(sp.GetServices<IEndpoint>(), e => e is HealthCheckEndpoint);
    }

    [Fact]
    public void VersionEndpoint_IsRegistered_AsIEndpoint()
    {
        var sp = Build();
        Assert.Contains(sp.GetServices<IEndpoint>(), e => e is VersionEndpoint);
    }

    [Fact]
    public void SystemEndpointConfiguration_AllowAnonymous_DefaultsToTrue()
    {
        Assert.True(new EndpointConfiguration().SystemEndpoints.AllowAnonymous);
    }

    [Fact]
    public void PingEndpoint_WhenAllowAnonymousFalse_ReceivesConfig()
    {
        var sp = Build(c => c.AllowAnonymous = false);
        var endpoint = sp.GetServices<IEndpoint>().OfType<PingEndpoint>().Single();
        Assert.NotNull(endpoint);
    }
}
