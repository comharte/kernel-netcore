namespace Comharte.Kernel.Infrastructure.EventServices.Publishers;

public interface IEventIdentifier
{
    Guid EventId { get; }
    long OutboxId { get; }
}

public interface IEventEnvelope : IEventIdentifier
{
    string CorrelationId { get; }
    string EventType { get; }
    EventMetadata Metadata { get; }
    BinaryData Payload { get; }
}

public record RoutedEventEnvelope
{
    public required IEventEnvelope Envelope { get; init; }

    public required string EventSubject { get; init; }
}

internal class EventEnvelope : IEventEnvelope
{
    public EventEnvelope(object eventPayload,
        IExecutionMetadata metadata,
        IIdentity identity,
        byte outboxStatusId)
    {
        EventId = Guid.NewGuid();
        CorrelationId = metadata.CorrelationId;
        var payloadType = eventPayload.GetType();
        EventType = payloadType.FullName ?? throw new InternalServiceException($"Event type cannot be determined for: {payloadType.Name}");
        Metadata = new EventMetadata()
        {
            IdentityRef = identity.GlobalId.ToString(),
            CausationId = metadata.RequestId
        };
        Payload = BinaryData.FromObjectAsJson(eventPayload);
        Outbox = new EventOutbox(EventId,
            EventType,
            CorrelationId,
            BinaryData.FromObjectAsJson(Metadata),
            Payload,
            outboxStatusId);
    }

    public EventEnvelope(EventOutbox outbox)
    {
        EventId = outbox.EventId;
        CorrelationId = outbox.CorrelationId;
        EventType = outbox.EventType;
        Metadata = outbox.Metadata?.ToObjectFromJson<EventMetadata>() ?? new();
        Payload = outbox.Payload;
        Outbox = outbox;
    }

    public long OutboxId { get => Outbox.Id; }

    public Guid EventId { get; }

    public string CorrelationId { get; }

    public string EventType { get; }

    public EventMetadata Metadata { get; }

    public BinaryData Payload { get; }

    public EventOutbox Outbox { get; }
}

public record EventMetadata
{
    public string? IdentityRef { get; init; }

    public string? CausationId { get; init; }
}