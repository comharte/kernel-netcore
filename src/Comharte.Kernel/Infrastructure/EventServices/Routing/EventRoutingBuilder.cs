namespace Comharte.Kernel.Infrastructure.EventServices.Routing;

public interface IEventRoutingBuilder
{
    public IEnumerable<EventRouting> BuildRoutes();
}

public interface IEventRoutingBuilderCollection
{
    public IEventRoutingBuilderCollection AddRoute(string eventType, EventRoute route);
}

public abstract class EventRoutingBuilder : IEventRoutingBuilder, IEventRoutingBuilderCollection
{
    private readonly Dictionary<string, HashSet<EventRoute>> _routes = [];

    public IEventRoutingBuilderCollection AddRoute(string eventType, EventRoute route)
    {
        if (!_routes.TryGetValue(eventType, out var routes))
        {
            routes = [];
            _routes[eventType] = routes;
        }

        routes.Add(route);

        return this;
    }

    public IEnumerable<EventRouting> BuildRoutes()
        => _routes.Select(route => new EventRouting()
        {
            EventType = route.Key,
            Routes = route.Value.AsReadOnly()
        });
}