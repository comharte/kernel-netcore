namespace Comharte.Kernel.Components.Repository.Events;

internal class EventOutboxRepository : IEventOutboxRepository
{
    private readonly IDomainDatabaseContextAccessor _databaseAccessor;

    private readonly EventOutboxOptions _options;

    public EventOutboxRepository(IDomainDatabaseContextAccessor databaseAccessor, EventOutboxOptions options)
    {
        _databaseAccessor = databaseAccessor;
        _options = options;
    }

    public void AddEvent<TEventOutbox>(TEventOutbox evt)
        where TEventOutbox : EventOutbox
        => _databaseAccessor.Context.Set<EventOutbox>().Add(evt);

    public void AddEvents<TEventOutbox>(IEnumerable<TEventOutbox> events)
        where TEventOutbox : EventOutbox
        => _databaseAccessor.Context.Set<EventOutbox>().AddRange(events);

    private async Task MarkAsAsync(IEnumerable<long> outboxIds, byte statusId, CancellationToken cancellationToken)
        => await _databaseAccessor.Context.Set<EventOutbox>().Where(e => outboxIds.Contains(e.Id))
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.ProcessStatusRef, statusId), cancellationToken);

    public async Task MarkAsSuccessAsync(IEnumerable<long> outboxIds, CancellationToken cancellationToken)
        => await MarkAsAsync(outboxIds, EventOutbox.Status.Success, cancellationToken);

    public async Task MarkAsFailuresAsync(IEnumerable<long> outboxIds, CancellationToken cancellationToken)
        => await MarkAsAsync(outboxIds, EventOutbox.Status.Failure, cancellationToken);

    public async Task MarkAsPartialFailuresAsync(IEnumerable<long> outboxIds, CancellationToken cancellationToken)
        => await MarkAsAsync(outboxIds, EventOutbox.Status.PartialFailuer, cancellationToken);

    public async Task RemoveAsync(IEnumerable<long> outboxIds, CancellationToken cancellationToken)
        => await _databaseAccessor.Context.Set<EventOutbox>().Where(e => outboxIds.Contains(e.Id))
        .ExecuteDeleteAsync(cancellationToken);

    public async Task HandledPublishedAsync(IEnumerable<long> outboxIds, CancellationToken cancellationToken)
    {
        if (_options.RemoveEntryOnSuccess)
        {
            await RemoveAsync(outboxIds, cancellationToken);
        }
        else
        {
            await MarkAsSuccessAsync(outboxIds, cancellationToken);
        }
    }

    public async Task SaveFailuresAsync(IEnumerable<EventOutboxFailure> failures, CancellationToken cancellationToken)
    {
        _databaseAccessor.Context.AddRange(failures);
        await _databaseAccessor.Context.SaveChangesAsync(cancellationToken);
    }
}