namespace Comharte.Kernel.Tests.Unit.Infrastructure.EventServices.Routing;

public class EventMappingTests
{
    private static readonly EventRoute Route = new() { Type = "ASB", Path = "queue" };

    // ── GetRoutes ─────────────────────────────────────────────────────────

    [Fact]
    public void GetRoutes_KnownEventType_ReturnsConfiguredRoutes()
    {
        var routingBuilder = new TestRoutingBuilder();
        routingBuilder.AddRoute("MyEvent", Route);
        var mapping = new EventMapping([routingBuilder], []);

        var routes = mapping.GetRoutes("MyEvent");

        Assert.Contains(Route, routes);
    }

    [Fact]
    public void GetRoutes_UnknownEventType_ReturnsEmpty()
    {
        var mapping = new EventMapping([], []);

        Assert.Empty(mapping.GetRoutes("Unknown"));
    }

    [Fact]
    public void GetRoutes_MultipleRoutingBuilders_MergesRoutes()
    {
        var routeA = new EventRoute { Type = "ASB", Path = "queueA" };
        var routeB = new EventRoute { Type = "ASB", Path = "queueB" };
        var builderA = new TestRoutingBuilder();
        builderA.AddRoute("MyEvent", routeA);
        var builderB = new TestRoutingBuilder();
        builderB.AddRoute("MyEvent", routeB);
        var mapping = new EventMapping([builderA, builderB], []);

        var routes = mapping.GetRoutes("MyEvent").ToList();

        Assert.Contains(routeA, routes);
        Assert.Contains(routeB, routes);
    }

    // ── GetSubjects ───────────────────────────────────────────────────────

    [Fact]
    public void GetSubjects_KnownEventType_ReturnsConfiguredSubjects()
    {
        var routingBuilder = new TestRoutingBuilder();
        routingBuilder.AddRoute("MyEvent", Route);
        var subjectBuilder = new TestSubjectBuilder();
        subjectBuilder.AddSubject("MyEvent", "custom-subject");
        subjectBuilder.ClearDefaultSubjects("MyEvent");
        var mapping = new EventMapping([routingBuilder], [subjectBuilder]);

        var subjects = mapping.GetSubjects("MyEvent");

        Assert.Contains("custom-subject", subjects);
    }

    [Fact]
    public void GetSubjects_UnknownEventType_ReturnsEmpty()
    {
        var mapping = new EventMapping([], []);

        Assert.Empty(mapping.GetSubjects("Unknown"));
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    private sealed class TestRoutingBuilder : EventRoutingBuilder { }

    private sealed class TestSubjectBuilder : EventSubjectBuilder { }
}
