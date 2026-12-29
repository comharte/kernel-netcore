namespace Comharte.Kernel.Tests.Unit.Infrastructure.EventServices.Publishers.Adapters.AzureServiceBus;

public class AzureServiceBusSenderPublisherAdapterTests
{
    private static readonly EventRoute AsbRoute = new() { Type = AzureServiceBusBuiltInRoutes.RouteType, Path = "queue" };

    // ── CanPublish ────────────────────────────────────────────────────────

    [Fact]
    public void CanPublish_AsbRoute_ReturnsTrue()
    {
        var adapter = BuildAdapter(new SpySender());

        Assert.True(adapter.CanPublish(AsbRoute));
    }

    [Fact]
    public void CanPublish_NonAsbRoute_ReturnsFalse()
    {
        var adapter = BuildAdapter(new SpySender());
        var otherRoute = new EventRoute { Type = "Other", Path = "queue" };

        Assert.False(adapter.CanPublish(otherRoute));
    }

    // ── Single message — success ──────────────────────────────────────────

    [Fact]
    public async Task TryPublishAsync_SingleEvent_CallsSendMessageAsync()
    {
        var sender = new SpySender();
        var adapter = BuildAdapter(sender);
        var envelope = new StubEnvelope();
        var events = SingleEventDict(envelope);
        var builder = new EventPublisherResultBuilder();

        await adapter.TryPublishAsync(events, builder, CancellationToken.None);

        Assert.True(sender.SendMessageCalled);
    }

    [Fact]
    public async Task TryPublishAsync_SingleEvent_Success_MarksEventCompleted()
    {
        var adapter = BuildAdapter(new SpySender());
        var envelope = new StubEnvelope();
        var builder = new EventPublisherResultBuilder();

        await adapter.TryPublishAsync(SingleEventDict(envelope), builder, CancellationToken.None);

        var result = builder.Build();
        Assert.Contains(envelope, result.Completed);
    }

    // ── Single message — failure ──────────────────────────────────────────

    [Fact]
    public async Task TryPublishAsync_SingleEvent_SenderThrows_MarksEventFailed()
    {
        var adapter = BuildAdapter(new ThrowingSender());
        var envelope = new StubEnvelope();
        var builder = new EventPublisherResultBuilder();

        await adapter.TryPublishAsync(SingleEventDict(envelope), builder, CancellationToken.None);

        var result = builder.Build();
        Assert.Single(result.Failuers);
        Assert.Equal(EventPublisherFailuer.WellKnownReasons.INTERNAL_PUBLISHER_ERROR, result.Failuers.First().Reason);
    }

    // ── Helpers ───────────────────────────────────────────────────────────

    private static AzureServiceBusSenderPublisherAdapter BuildAdapter(IAzureServiceBusSender sender)
    {
        var factory = new StubSenderFactory(sender);
        return new AzureServiceBusSenderPublisherAdapter(factory, NullLogger<AzureServiceBusSenderPublisherAdapter>.Instance);
    }

    private static Dictionary<EventRoute, Queue<RoutedEventEnvelope>> SingleEventDict(IEventEnvelope envelope)
        => new()
        {
            [AsbRoute] = new Queue<RoutedEventEnvelope>([new RoutedEventEnvelope { Envelope = envelope, EventSubject = "subject" }])
        };

    // ── Fixtures ──────────────────────────────────────────────────────────

    private sealed class StubSenderFactory : IAzureServiceBusSenderFactory
    {
        private readonly IAzureServiceBusSender _sender;
        public StubSenderFactory(IAzureServiceBusSender sender) => _sender = sender;
        public IAzureServiceBusSender CreateSender(string key) => _sender;
    }

    private sealed class SpySender : IAzureServiceBusSender
    {
        public bool IsClosed => false;
        public bool SendMessageCalled { get; private set; }

        public Task SendMessageAsync(ServiceBusMessage message, CancellationToken cancellationToken)
        {
            SendMessageCalled = true;
            return Task.CompletedTask;
        }

        public Task SendMessagesAsync(ServiceBusMessageBatch message, CancellationToken cancellationToken)
            => Task.CompletedTask;

        public ValueTask<ServiceBusMessageBatch> CreateMessageBatchAsync(CancellationToken cancellationToken)
            => throw new NotSupportedException();
    }

    private sealed class ThrowingSender : IAzureServiceBusSender
    {
        public bool IsClosed => false;

        public Task SendMessageAsync(ServiceBusMessage message, CancellationToken cancellationToken)
            => throw new InvalidOperationException("Send failed.");

        public Task SendMessagesAsync(ServiceBusMessageBatch message, CancellationToken cancellationToken)
            => throw new NotSupportedException();

        public ValueTask<ServiceBusMessageBatch> CreateMessageBatchAsync(CancellationToken cancellationToken)
            => throw new NotSupportedException();
    }

    private sealed class StubEnvelope : IEventEnvelope
    {
        public Guid EventId { get; } = Guid.NewGuid();
        public long OutboxId { get; } = 0;
        public string CorrelationId { get; } = "corr-id";
        public string EventType { get; } = "TestEvent";
        public EventMetadata Metadata { get; } = new();
        public BinaryData Payload { get; } = BinaryData.FromString("{}");
    }
}
