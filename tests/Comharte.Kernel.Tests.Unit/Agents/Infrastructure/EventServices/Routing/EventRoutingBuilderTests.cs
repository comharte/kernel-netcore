namespace Comharte.Kernel.Tests.Unit.Infrastructure.EventServices.Routing;

public class EventRoutingBuilderTests
{
    [Fact]
    public void AddRoute_ReturnsBuilderInstance_ForFluentChaining()
    {
        var builder = new TestRoutingBuilder();

        var returned = builder.AddRoute("EventA", new EventRoute { Type = "T", Path = "P" });

        Assert.Same(builder, returned);
    }

    [Fact]
    public void BuildRoutes_SingleRoute_ReturnsCorrectEventRouting()
    {
        var route = new EventRoute { Type = "ASB", Path = "queue" };
        var builder = new TestRoutingBuilder();
        builder.AddRoute("MyEvent", route);

        var routing = builder.BuildRoutes().Single();

        Assert.Equal("MyEvent", routing.EventType);
        Assert.Contains(route, routing.Routes);
    }

    [Fact]
    public void BuildRoutes_MultipleRoutesForSameEventType_AllPresent()
    {
        var route1 = new EventRoute { Type = "ASB", Path = "queue1" };
        var route2 = new EventRoute { Type = "ASB", Path = "queue2" };
        var builder = new TestRoutingBuilder();
        builder.AddRoute("MyEvent", route1);
        builder.AddRoute("MyEvent", route2);

        var routing = builder.BuildRoutes().Single();

        Assert.Contains(route1, routing.Routes);
        Assert.Contains(route2, routing.Routes);
    }

    [Fact]
    public void BuildRoutes_TwoDistinctEventTypes_ProduceTwoRoutings()
    {
        var builder = new TestRoutingBuilder();
        builder.AddRoute("EventA", new EventRoute { Type = "T", Path = "PA" });
        builder.AddRoute("EventB", new EventRoute { Type = "T", Path = "PB" });

        var routings = builder.BuildRoutes().ToList();

        Assert.Equal(2, routings.Count);
        Assert.Contains(routings, r => r.EventType == "EventA");
        Assert.Contains(routings, r => r.EventType == "EventB");
    }

    [Fact]
    public void BuildRoutes_DuplicateRoute_DeduplicatedInOutput()
    {
        var route = new EventRoute { Type = "T", Path = "P" };
        var builder = new TestRoutingBuilder();
        builder.AddRoute("MyEvent", route);
        builder.AddRoute("MyEvent", route);

        var routing = builder.BuildRoutes().Single();

        Assert.Single(routing.Routes);
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    private sealed class TestRoutingBuilder : EventRoutingBuilder { }
}
