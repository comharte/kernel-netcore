namespace Comharte.Kernel.Infrastructure.EventServices.Routing;

internal interface IEventMapping
{
    public IEnumerable<EventRoute> GetRoutes(string eventType);

    public IEnumerable<string> GetSubjects(string eventType);
}

internal class EventMapping : IEventMapping
{
    private readonly Dictionary<string, ImmutableHashSet<EventRoute>> _routes;

    private readonly Dictionary<string, ImmutableHashSet<string>> _subjects;

    public EventMapping(IEnumerable<IEventRoutingBuilder> routingBuilders, IEnumerable<IEventSubjectBuilder> eventSubjectBuilders)
    {
        _routes = routingBuilders.SelectMany(builder => builder.BuildRoutes())
            .GroupBy(route => route.EventType, route => route.Routes)
            .ToDictionary(group => group.Key, group => group.SelectMany(routes => routes).ToImmutableHashSet());

        _subjects = eventSubjectBuilders.SelectMany(builder => builder.BuildSubjects(_routes.Keys))
            .GroupBy(subject => subject.EventType, subject => subject.Subjects)
            .ToDictionary(group => group.Key, group => group.SelectMany(subjects => subjects).ToImmutableHashSet());
    }

    public IEnumerable<EventRoute> GetRoutes(string eventType)
        => _routes.TryGetValue(eventType, out var routes) ? routes : [];

    public IEnumerable<string> GetSubjects(string eventType)
        => _subjects.TryGetValue(eventType, out var subjects) ? subjects : [];
}