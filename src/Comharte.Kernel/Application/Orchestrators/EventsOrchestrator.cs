namespace Comharte.Kernel.Application.Orchestrators;

internal interface IEventsOrchestrator
{
    public Task SaveEventsAsync(CancellationToken cancellationToken);

    public Task PublishEventsAsync(CancellationToken cancellationToken);
}

internal sealed class EventsOrchestrator : IEventsOrchestrator
{
    private readonly IEventService _eventService;

    private readonly IApplicationEventStoreConsumer _applicationEvents;

    private readonly IEntityTracker _entityTracker;

    public EventsOrchestrator(IEventService eventService, IApplicationEventStoreConsumer applicationEvents, IEntityTracker entityTracker)
    {
        _eventService = eventService;
        _applicationEvents = applicationEvents;
        _entityTracker = entityTracker;
    }

    private IEnumerable<IEventStoreConsumer> GetEventStores()
        => _entityTracker.GetTrackedEntities<IEventStoreConsumer>().Concat([_applicationEvents]);

    private Queue<object> CollectEvents()
    {
        var events = new Queue<object>();
        foreach (var eventStore in GetEventStores())
        {
            while (eventStore.TryDequeue(out var eventData))
            {
                events.Enqueue(eventData);
            }
        }
        return events;
    }

    public async Task SaveEventsAsync(CancellationToken cancellationToken)
        => await _eventService.SaveEventsAsync(CollectEvents(), cancellationToken);

    public async Task PublishEventsAsync(CancellationToken cancellationToken)
        => await _eventService.PublishAsync(cancellationToken);
}