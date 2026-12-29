namespace Comharte.Kernel.Infrastructure.EventServices;

public class EventServiceOptions : LockedOptions
{
    private readonly byte _outboxInitialStatusId;

    private readonly bool _persistEvents;

    private readonly bool _publishEvents;

    public EventServiceOptions(Action<EventServiceOptions>? configure)
    {
        configure?.Invoke(this);
        Lock();

        _outboxInitialStatusId = ServiceMode switch
        {
            EventServiceMode.WORKER => EventOutbox.Status.Enqueued,
            EventServiceMode.SERVER => EventOutbox.Status.Pending,
            EventServiceMode.SERVER_WITHOUT_OUTBOX => EventOutbox.Status.Undefined,
            _ => throw new InternalServiceException("Unsupported event service Mode")
        };

        _persistEvents = !ServiceMode.Equals(EventServiceMode.SERVER_WITHOUT_OUTBOX);
        _publishEvents = !ServiceMode.Equals(EventServiceMode.WORKER);
    }

    public byte OutboxInitialStatusId { get => _outboxInitialStatusId; }

    private EventServiceMode _serviceMode;

    public EventServiceMode ServiceMode
    {
        get => _serviceMode;
        set => _serviceMode = ThrowIfLocked(value);
    }

    public bool PersistEvents => _persistEvents;

    public bool PublishEvents => _publishEvents;
}