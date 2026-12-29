namespace Comharte.Kernel.Components.EventStore;

public class EventStore : EventStoreBase, IEventStoreProducer, IEventStoreConsumer
{
    public new void Enqueue<TEvent>(TEvent eventData, int priority = PriorityDefault)
        where TEvent : class
        => base.Enqueue(eventData, priority);

    public new bool TryDequeue([MaybeNullWhen(false)] out object eventData)
        => base.TryDequeue(out eventData);
}
