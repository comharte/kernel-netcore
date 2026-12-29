namespace Comharte.Kernel.Components.Repository.Events;

public class EventOutbox
{
    public static class Status
    {
        public const byte Undefined = 0;
        public const byte Enqueued = 10;
        public const byte Pending = 20;
        public const byte Success = 30;
        public const byte Failure = 40;
        public const byte PartialFailuer = 50;
    }

    public EventOutbox(Guid eventId, string eventType, string? correlationId, BinaryData? metadata, BinaryData payload, byte statusId = Status.Enqueued)
    {
        CorrelationId = correlationId ?? string.Empty;
        EventId = eventId;
        EventType = eventType;
        Metadata = metadata;
        Payload = payload;

        Id = 0;
        ProcessId = Guid.Empty;
        ProcessStatusRef = statusId;
        ProcessFailures = 0;
        ProcessDate = DateTime.UtcNow;
    }

    public EventOutbox(string eventType, string? correlationId, BinaryData? metadata, BinaryData payload)
        : this(Guid.NewGuid(), eventType, correlationId, metadata, payload)
    { }

    private EventOutbox()
    { }

    public long Id { get; private set; }

    public Guid ProcessId { get; private set; }

    public byte ProcessStatusRef { get; private set; }

    public int ProcessFailures { get; private set; }

    public DateTime ProcessDate { get; private set; }

    public Guid EventId { get; private set; }

    public string CorrelationId { get; set; } = null!;

    public string EventType { get; set; } = null!;

    public BinaryData? Metadata { get; protected set; }

    public BinaryData Payload { get; private set; } = null!;

    private void MarkAs(byte status)
    {
        ProcessStatusRef = status;
        ProcessDate = DateTime.UtcNow;
    }

    public void MarkAsPending(Guid processId)
    {
        ProcessId = processId;
        MarkAs(Status.Pending);
    }

    public void MarkAsSuccess() => MarkAs(Status.Success);

    public void MarkAsFailure()
    {
        MarkAs(Status.Failure);
        ProcessFailures++;
    }
}