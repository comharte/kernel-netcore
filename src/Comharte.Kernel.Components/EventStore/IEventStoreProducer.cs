namespace Comharte.Kernel.Components.EventStore;

public interface IEventStoreProducer
{
    void Enqueue<TEvent>(TEvent eventData, int priority = EventStore.PriorityDefault)
        where TEvent : class;
}
