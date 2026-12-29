namespace Comharte.Kernel.Infrastructure.EventServices;

internal class EventService : IEventService
{
    private readonly Queue<IEventEnvelope> _eventsToPublish = [];

    private readonly IEventServiceWorker _worker;

    private readonly IEventOutboxRepository _repository;

    private readonly IExecutionMetadataProvider _executionMetadataProvider;

    private readonly IIdentityProvider _identityProvider;

    private readonly EventServiceOptions _options;

    public EventService(IEventServiceWorker worker,
        IEventOutboxRepository repository,
        IExecutionMetadataProvider executionMetadataProvider,
        IIdentityProvider identityProvider,
        EventServiceOptions options)
    {
        _worker = worker;
        _repository = repository;
        _executionMetadataProvider = executionMetadataProvider;
        _identityProvider = identityProvider;
        _options = options;
    }

    public async Task PublishAsync(CancellationToken cancellationToken)
        => await _worker.TryPublishEventsAsync(_eventsToPublish, cancellationToken);

    public async Task SaveEventsAsync(Queue<object> events, CancellationToken cancellationToken)
    {
        while (events.TryDequeue(out var eventPayload))
        {
            var eventEnvelope = new EventEnvelope(eventPayload,
                _executionMetadataProvider.GetCurrent(),
                _identityProvider.GetIdentity(),
                _options.OutboxInitialStatusId);

            if (_options.PersistEvents)
            {
                _repository.AddEvent(eventEnvelope.Outbox);
            }

            if (_options.PublishEvents)
            {
                _eventsToPublish.Enqueue(eventEnvelope);
            }
        }
    }
}