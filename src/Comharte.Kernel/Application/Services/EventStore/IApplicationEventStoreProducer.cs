namespace Comharte.Kernel.Application.Services.EventStore;

public interface IApplicationEventStoreProducer
{
    void Enqueue<TEvent>(TEvent eventData, int priority = EventStoreBase.PriorityDefault)
        where TEvent : class, IEvent;
}
