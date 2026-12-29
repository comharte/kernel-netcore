namespace Comharte.Kernel.Components.EventStore;

public abstract class EventStoreBase
{
    public const int PriorityHigh = 10;
    public const int PriorityDefault = 100;
    public const int PriorityLast = 1000;

    private readonly SortedDictionary<int, Queue<object>> _eventQueues = [];

    protected void Enqueue<TEvent>(TEvent eventData, int priority = PriorityDefault)
        where TEvent : class
    {
        if (!_eventQueues.TryGetValue(priority, out var queue))
        {
            queue = new Queue<object>();
            _eventQueues[priority] = queue;
        }

        queue.Enqueue(eventData);
    }

    protected bool TryDequeue([MaybeNullWhen(false)] out object eventData)
    {
        foreach (var queue in _eventQueues.Values)
        {
            if (queue.Count > 0)
            {
                eventData = queue.Dequeue();
                return true;
            }
        }

        eventData = null;
        return false;
    }
}
