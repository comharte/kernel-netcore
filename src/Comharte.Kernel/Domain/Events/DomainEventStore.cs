namespace Comharte.Kernel.Domain.Events;

public enum OrderPriority
{
    HIGH = EventStoreBase.PriorityHigh,
    DEFAULT = EventStoreBase.PriorityDefault,
    LAST = EventStoreBase.PriorityLast,
}

public class DomainEventStore : EventStoreBase, IDomainEventStoreConsumer
{
    public void EnqueueEvent<TEvent>(TEvent eventData, OrderPriority priority = OrderPriority.DEFAULT)
        where TEvent : class, IEvent
    {
        Enqueue(eventData, (int)priority);
    }

    public new bool TryDequeue([MaybeNullWhen(false)] out object eventData)
        => base.TryDequeue(out eventData);
}
