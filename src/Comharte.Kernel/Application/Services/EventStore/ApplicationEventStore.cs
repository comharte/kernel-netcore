namespace Comharte.Kernel.Application.Services.EventStore;

internal class ApplicationEventStore : EventStoreBase, IApplicationEventStoreProducer, IApplicationEventStoreConsumer
{
    public new void Enqueue<TEvent>(TEvent eventData, int priority = PriorityDefault)
        where TEvent : class, IEvent
        => base.Enqueue(eventData, priority);

    public new bool TryDequeue([MaybeNullWhen(false)] out object eventData)
        => base.TryDequeue(out eventData);
}
