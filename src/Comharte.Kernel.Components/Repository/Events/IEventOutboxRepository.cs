namespace Comharte.Kernel.Components.Repository.Events;

public interface IEventOutboxRepository
{
    public void AddEvent<TEventOutbox>(TEventOutbox evt)
        where TEventOutbox : EventOutbox;

    public void AddEvents<TEventOutbox>(IEnumerable<TEventOutbox> events)
        where TEventOutbox : EventOutbox;

    public Task SaveFailuresAsync(IEnumerable<EventOutboxFailure> failures, CancellationToken cancellationToken);

    public Task HandledPublishedAsync(IEnumerable<long> outboxIds, CancellationToken cancellationToken);

    public Task RemoveAsync(IEnumerable<long> outboxIds, CancellationToken cancellationToken);

    public Task MarkAsSuccessAsync(IEnumerable<long> outboxIds, CancellationToken cancellationToken);

    public Task MarkAsFailuresAsync(IEnumerable<long> outboxIds, CancellationToken cancellationToken);

    public Task MarkAsPartialFailuresAsync(IEnumerable<long> outboxIds, CancellationToken cancellationToken);
}