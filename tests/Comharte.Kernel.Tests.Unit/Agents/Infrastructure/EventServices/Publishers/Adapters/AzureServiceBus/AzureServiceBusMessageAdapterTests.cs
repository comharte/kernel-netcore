namespace Comharte.Kernel.Tests.Unit.Infrastructure.EventServices.Publishers.Adapters.AzureServiceBus;

public class AzureServiceBusMessageAdapterTests
{
    [Fact]
    public void Constructor_SetsSubjectFromRoutedEnvelope()
    {
        var envelope = new StubEnvelope();
        var adapter = new AzureServiceBusMessageAdapter(new RoutedEventEnvelope { Envelope = envelope, EventSubject = "test-subject" });

        Assert.Equal("test-subject", adapter.Subject);
    }

    [Fact]
    public void Constructor_SetsMessageIdFromEventId()
    {
        var envelope = new StubEnvelope();
        var adapter = new AzureServiceBusMessageAdapter(new RoutedEventEnvelope { Envelope = envelope, EventSubject = "s" });

        Assert.Equal(envelope.EventId.ToString(), adapter.MessageId);
    }

    [Fact]
    public void Constructor_SetsCorrelationIdFromEnvelope()
    {
        var envelope = new StubEnvelope { TestCorrelationId = "corr-123" };
        var adapter = new AzureServiceBusMessageAdapter(new RoutedEventEnvelope { Envelope = envelope, EventSubject = "s" });

        Assert.Equal("corr-123", adapter.CorrelationId);
    }

    [Fact]
    public void Constructor_SetsBodyFromPayload()
    {
        var payload = BinaryData.FromString("{\"key\":\"value\"}");
        var envelope = new StubEnvelope { TestPayload = payload };
        var adapter = new AzureServiceBusMessageAdapter(new RoutedEventEnvelope { Envelope = envelope, EventSubject = "s" });

        Assert.Equal(payload.ToArray(), adapter.Body.ToArray());
    }

    [Fact]
    public void EventIdentifier_ReferencesOriginalEnvelope()
    {
        var envelope = new StubEnvelope();
        var adapter = new AzureServiceBusMessageAdapter(new RoutedEventEnvelope { Envelope = envelope, EventSubject = "s" });

        Assert.Same(envelope, adapter.EventIdentifier);
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    private sealed class StubEnvelope : IEventEnvelope
    {
        public Guid EventId { get; } = Guid.NewGuid();
        public long OutboxId { get; } = 0;
        public string TestCorrelationId { get; init; } = "corr-id";
        public string CorrelationId => TestCorrelationId;
        public string EventType { get; } = "TestEvent";
        public EventMetadata Metadata { get; } = new();
        public BinaryData TestPayload { get; init; } = BinaryData.FromString("{}");
        public BinaryData Payload => TestPayload;
    }
}
