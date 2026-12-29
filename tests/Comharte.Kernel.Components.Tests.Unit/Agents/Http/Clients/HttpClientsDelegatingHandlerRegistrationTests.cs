namespace Comharte.Kernel.Components.Tests.Unit.Agents.Http.Clients;

public class HttpClientsDelegatingHandlerRegistrationTests
{
    private class TestHandler : DelegatingHandler;

    private class OtherHandler : DelegatingHandler;

    [Fact]
    public void AddDelegatingHandler_RegistersHandlerAsTransient_InServices()
    {
        var services = new ServiceCollection();
        var registration = new HttpClientsDelegatingHandlerRegistration(services);

        registration.AddDelegatingHandler<TestHandler>();

        Assert.Contains(services, d => d.ServiceType == typeof(TestHandler)
                                   && d.Lifetime == ServiceLifetime.Transient);
    }

    [Fact]
    public void GetGlobalClientBuilders_ReturnsGlobalHandler_WhenAddedWithoutKey()
    {
        var services = new ServiceCollection();
        var registration = new HttpClientsDelegatingHandlerRegistration(services);

        registration.AddDelegatingHandler<TestHandler>();

        Assert.Single(registration.GetGlobalClientBuilders());
    }

    [Fact]
    public void GetDedicatedClientBuilders_ReturnsEmpty_WhenNoHandlersForKey()
    {
        var services = new ServiceCollection();
        var registration = new HttpClientsDelegatingHandlerRegistration(services);

        var builders = registration.GetDedicatedClientBuilders("unknown-client");

        Assert.Empty(builders);
    }

    [Fact]
    public void GetDedicatedClientBuilders_ReturnsBuilders_ForRegisteredClient()
    {
        var services = new ServiceCollection();
        var registration = new HttpClientsDelegatingHandlerRegistration(services);

        registration.AddDelegatingHandler<TestHandler>("my-client");

        Assert.Single(registration.GetDedicatedClientBuilders("my-client"));
    }

    [Fact]
    public void GetDedicatedClientBuilders_DoesNotReturnHandler_ForDifferentClient()
    {
        var services = new ServiceCollection();
        var registration = new HttpClientsDelegatingHandlerRegistration(services);

        registration.AddDelegatingHandler<TestHandler>("client-a");

        Assert.Empty(registration.GetDedicatedClientBuilders("client-b"));
    }

    [Fact]
    public void GetGlobalClientBuilders_DoesNotIncludeDedicatedHandlers()
    {
        var services = new ServiceCollection();
        var registration = new HttpClientsDelegatingHandlerRegistration(services);

        registration.AddDelegatingHandler<TestHandler>("dedicated-client");

        Assert.Empty(registration.GetGlobalClientBuilders());
    }

    [Fact]
    public void AddDelegatingHandler_WithFactory_DoesNotRegisterInServices()
    {
        var services = new ServiceCollection();
        var registration = new HttpClientsDelegatingHandlerRegistration(services);

        registration.AddDelegatingHandler(() => new TestHandler());

        Assert.DoesNotContain(services, d => d.ServiceType == typeof(TestHandler));
    }

    [Fact]
    public void GetGlobalClientBuilders_ReturnsSnapshot_NotLiveQueue()
    {
        var services = new ServiceCollection();
        var registration = new HttpClientsDelegatingHandlerRegistration(services);
        registration.AddDelegatingHandler<TestHandler>();

        var snapshot = registration.GetGlobalClientBuilders();
        registration.AddDelegatingHandler<OtherHandler>();

        Assert.Single(snapshot);
    }
}
