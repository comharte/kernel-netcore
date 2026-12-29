namespace Comharte.Kernel.Infrastructure.EventServices.Publishers;

internal interface IEventPublisherSessions
{
    public Task<EventPublisherResult> PublishAsyc(CancellationToken cancellationToken);
}

internal interface IEventPublisherSession
{
    public bool TryEnqueueEvent(IEventEnvelope eventEnvelope);

    public Task PublishAsyc(CancellationToken cancellationToken);
}

internal class EventPublisherSessions : IEventPublisherSessions
{
    private readonly EventPublisherResultBuilder _resultBuilder;

    private readonly IEnumerable<IEventPublisherSession> _sessions;

    public EventPublisherSessions(IEnumerable<IEventPublisher> publishers, Queue<IEventEnvelope> eventEnvelopes, IEventMapping routingMap)
        : this(new EventPublisherResultBuilder(), publishers, eventEnvelopes, routingMap)
    { }

    internal EventPublisherSessions(EventPublisherResultBuilder resultBuilder, IEnumerable<IEventPublisher> publishers, Queue<IEventEnvelope> eventEnvelopes, IEventMapping routingMap)
        : this(resultBuilder, publishers.Select(publisher => new EventPublisherSession(publisher, routingMap, resultBuilder)).ToList(), eventEnvelopes)
    { }

    internal EventPublisherSessions(EventPublisherResultBuilder resultBuilder, IEnumerable<IEventPublisherSession> sessions, Queue<IEventEnvelope> eventEnvelopes)
    {
        _resultBuilder = resultBuilder;
        _sessions = sessions;

        while (eventEnvelopes.TryDequeue(out var eventEnvelope))
        {
            var enqueued = false;

            foreach (var session in _sessions)
            {
                if (session.TryEnqueueEvent(eventEnvelope))
                {
                    enqueued = true;
                }
            }

            if (!enqueued)
            {
                _resultBuilder.AddRouteNotFoundFailuer(eventEnvelope);
            }
        }
    }

    public async Task<EventPublisherResult> PublishAsyc(CancellationToken cancellationToken)
    {
        await Task.WhenAll(_sessions.Select(s => s.PublishAsyc(cancellationToken)));
        return _resultBuilder.Build();
    }
}

internal class EventPublisherSession : IEventPublisherSession
{
    private readonly Dictionary<EventRoute, Queue<RoutedEventEnvelope>> _events = [];

    private readonly IEventPublisher _publisher;

    private readonly IEventPublisherResultBuilder _resultBuilder;

    private readonly IEventMapping _routingMap;

    public EventPublisherSession(IEventPublisher publisher,
        IEventMapping routingMap,
        IEventPublisherResultBuilder resultBuilder)
    {
        _routingMap = routingMap;
        _publisher = publisher;
        _resultBuilder = resultBuilder;
    }

    public async Task PublishAsyc(CancellationToken cancellationToken)
        => await _publisher.TryPublishAsync(_events, _resultBuilder, cancellationToken);

    public bool TryEnqueueEvent(IEventEnvelope eventEnvelope)
    {
        var validRoutes = _routingMap.GetRoutes(eventEnvelope.EventType)
            .Where(route => _publisher.CanPublish(route))
            .ToList();

        if (validRoutes.Count == 0)
        {
            return false;
        }

        var validSubjects = _routingMap.GetSubjects(eventEnvelope.EventType);

        if (!validSubjects.Any())
        {
            _resultBuilder.AddSubjectNotFoundFailuer(eventEnvelope);
            return true;
        }

        foreach (var validRoute in validRoutes)
        {
            if (!_events.TryGetValue(validRoute, out var routeEvents))
            {
                routeEvents = new Queue<RoutedEventEnvelope>();
                _events[validRoute] = routeEvents;
            }

            foreach (var validSubject in validSubjects)
            {
                routeEvents.Enqueue(new RoutedEventEnvelope
                {
                    Envelope = eventEnvelope,
                    EventSubject = validSubject
                });
            }
        }

        return true;
    }
}