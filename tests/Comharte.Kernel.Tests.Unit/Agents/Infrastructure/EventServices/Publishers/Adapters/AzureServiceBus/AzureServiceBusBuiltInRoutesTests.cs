namespace Comharte.Kernel.Tests.Unit.Infrastructure.EventServices.Publishers.Adapters.AzureServiceBus;

public class AzureServiceBusBuiltInRoutesTests
{
    // ── Route type constant ───────────────────────────────────────────────

    [Fact]
    public void RouteType_IsAzureServiceBus()
    {
        Assert.Equal("AzureServiceBus", AzureServiceBusBuiltInRoutes.RouteType);
    }

    // ── Built-in route fields ─────────────────────────────────────────────

    [Fact]
    public void GlobalEvents_HasCorrectType()
    {
        Assert.Equal(AzureServiceBusBuiltInRoutes.RouteType, AzureServiceBusBuiltInRoutes.GlobalEvents.Type);
    }

    [Fact]
    public void GlobalEvents_PathMatchesFieldName()
    {
        Assert.Equal("GlobalEvents", AzureServiceBusBuiltInRoutes.GlobalEvents.Path);
    }

    [Fact]
    public void GlobalAuditEvents_PathMatchesFieldName()
    {
        Assert.Equal("GlobalAuditEvents", AzureServiceBusBuiltInRoutes.GlobalAuditEvents.Path);
    }

    [Fact]
    public void GlobalProcessing_PathMatchesFieldName()
    {
        Assert.Equal("GlobalProcessing", AzureServiceBusBuiltInRoutes.GlobalProcessing.Path);
    }

    [Fact]
    public void InternalProcessing_PathMatchesFieldName()
    {
        Assert.Equal("InternalProcessing", AzureServiceBusBuiltInRoutes.InternalProcessing.Path);
    }

    [Fact]
    public void InternalDistributedProcessing_PathMatchesFieldName()
    {
        Assert.Equal("InternalDistributedProcessing", AzureServiceBusBuiltInRoutes.InternalDistributedProcessing.Path);
    }

    [Fact]
    public void InternalDistributedProcessing_HasCorrectType()
    {
        Assert.Equal(AzureServiceBusBuiltInRoutes.RouteType, AzureServiceBusBuiltInRoutes.InternalDistributedProcessing.Type);
    }

    // ── IsAzureServiceBusRoute ────────────────────────────────────────────

    [Fact]
    public void IsAzureServiceBusRoute_AsbRoute_ReturnsTrue()
    {
        var route = new EventRoute { Type = AzureServiceBusBuiltInRoutes.RouteType, Path = "queue" };

        Assert.True(route.IsAzureServiceBusRoute());
    }

    [Fact]
    public void IsAzureServiceBusRoute_OtherRouteType_ReturnsFalse()
    {
        var route = new EventRoute { Type = "Other", Path = "queue" };

        Assert.False(route.IsAzureServiceBusRoute());
    }

    // ── Extension helpers ─────────────────────────────────────────────────

    [Fact]
    public void AddAzureServiceBusRoute_SetsCorrectRouteType()
    {
        var builder = new TestRoutingBuilder();
        builder.AddAzureServiceBusRoute("MyEvent", "my-queue");

        var route = builder.BuildRoutes().Single().Routes.Single();

        Assert.Equal(AzureServiceBusBuiltInRoutes.RouteType, route.Type);
    }

    [Fact]
    public void AddAzureServiceBusRoute_SetsCorrectPath()
    {
        var builder = new TestRoutingBuilder();
        builder.AddAzureServiceBusRoute("MyEvent", "my-queue");

        var route = builder.BuildRoutes().Single().Routes.Single();

        Assert.Equal("my-queue", route.Path);
    }

    [Fact]
    public void AddAzureServiceBusRoute_Generic_UsesFullTypeName()
    {
        var builder = new TestRoutingBuilder();
        builder.AddAzureServiceBusRoute<TestEvent>("my-queue");

        var routing = builder.BuildRoutes().Single();

        Assert.Equal(typeof(TestEvent).FullName, routing.EventType);
    }

    [Fact]
    public void AddAzureServiceBusGlobalEventsRoute_UsesGlobalEventsPath()
    {
        var builder = new TestRoutingBuilder();
        builder.AddAzureServiceBusGlobalEventsRoute<TestEvent>();

        var route = builder.BuildRoutes().Single().Routes.Single();

        Assert.Equal(AzureServiceBusBuiltInRoutes.GlobalEvents.Path, route.Path);
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    private sealed class TestRoutingBuilder : EventRoutingBuilder { }

    private sealed class TestEvent { }
}
