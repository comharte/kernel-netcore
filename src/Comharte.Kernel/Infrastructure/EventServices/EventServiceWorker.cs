namespace Comharte.Kernel.Infrastructure.EventServices;

internal interface IEventServiceWorker
{
    public Task<bool> TryPublishEventsAsync(Queue<IEventEnvelope> events, CancellationToken cancellationToken);
}

internal class EventServiceWorker : IEventServiceWorker
{
    private readonly IEnumerable<IEventPublisher> _publishers;

    private readonly IEventMapping _routingMap;

    private readonly IEventOutboxRepositoryFactory _repositoryFactory;

    private readonly ILogger<EventServiceWorker> _logger;

    public EventServiceWorker(IEnumerable<IEventPublisher> publishers,
        IEventOutboxRepositoryFactory repositoryFactory,
        IEventMapping routingMap,
        ILogger<EventServiceWorker> logger)
    {
        _publishers = publishers;
        _repositoryFactory = repositoryFactory;
        _logger = logger;
        _routingMap = routingMap;
    }

    public async Task<bool> TryPublishEventsAsync(Queue<IEventEnvelope> events, CancellationToken cancellationToken)
    {
        try
        {
            var sessions = new EventPublisherSessions(_publishers, events, _routingMap);

            var result = await sessions.PublishAsyc(cancellationToken);

            await HandleResults(result, cancellationToken);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Unhandled exception while publishing events.");
            return false;
        }
    }

    private async Task HandleResults(EventPublisherResult results, CancellationToken cancellationToken)
    {
        var repository = _repositoryFactory.Create();

        if (results.Completed.Count > 0)
        {
            await repository.HandledPublishedAsync(results.Completed.Select(s => s.OutboxId), cancellationToken);
        }

        if (results.Failed.Count > 0)
        {
            await repository.MarkAsFailuresAsync(results.Failed.Select(s => s.OutboxId), cancellationToken);
        }

        if (results.PartiallyFailed.Count > 0)
        {
            await repository.MarkAsPartialFailuresAsync(results.PartiallyFailed.Select(s => s.OutboxId), cancellationToken);
        }

        if (results.Failuers.Count > 0)
        {
            await repository.SaveFailuresAsync(results.Failuers.Select(f => EventOutboxFailure.Create(f.EventIdentifier.OutboxId, f.PathDetails ?? string.Empty, f.Reason)).ToList(), cancellationToken);
        }
    }
}