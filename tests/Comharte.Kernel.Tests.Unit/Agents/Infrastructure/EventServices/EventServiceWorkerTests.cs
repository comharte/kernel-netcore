namespace Comharte.Kernel.Tests.Unit.Infrastructure.EventServices;

public class EventServiceWorkerTests
{
    private static readonly EventRoute TestRoute = new() { Type = "Test", Path = "queue" };

    // ── Return value ──────────────────────────────────────────────────────

    [Fact]
    public async Task TryPublishEventsAsync_NoEvents_ReturnsTrue()
    {
        var worker = BuildWorker([new CompletingPublisher()]);

        var result = await worker.TryPublishEventsAsync(new Queue<IEventEnvelope>(), CancellationToken.None);

        Assert.True(result);
    }

    [Fact]
    public async Task TryPublishEventsAsync_PublisherThrows_ReturnsFalse()
    {
        var worker = BuildWorker([new ThrowingPublisher()]);

        var result = await worker.TryPublishEventsAsync(new Queue<IEventEnvelope>([new StubEnvelope()]), CancellationToken.None);

        Assert.False(result);
    }

    // ── HandleResults — completed ─────────────────────────────────────────

    [Fact]
    public async Task TryPublishEventsAsync_CompletedEvents_CallsHandledPublishedAsync()
    {
        var repository = new SpyRepository();
        var worker = BuildWorker([new CompletingPublisher()], repository);

        await worker.TryPublishEventsAsync(new Queue<IEventEnvelope>([new StubEnvelope(outboxId: 42)]), CancellationToken.None);

        Assert.True(repository.HandledPublishedCalled);
    }

    [Fact]
    public async Task TryPublishEventsAsync_CompletedEvents_PassesCorrectOutboxIds()
    {
        var repository = new SpyRepository();
        var worker = BuildWorker([new CompletingPublisher()], repository);

        await worker.TryPublishEventsAsync(new Queue<IEventEnvelope>([new StubEnvelope(outboxId: 99)]), CancellationToken.None);

        Assert.Contains(99L, repository.HandledPublishedIds);
    }

    // ── HandleResults — failed ────────────────────────────────────────────

    [Fact]
    public async Task TryPublishEventsAsync_FailedEvents_CallsMarkAsFailuresAsync()
    {
        var repository = new SpyRepository();
        var worker = BuildWorker([new FailingPublisher()], repository);

        await worker.TryPublishEventsAsync(new Queue<IEventEnvelope>([new StubEnvelope()]), CancellationToken.None);

        Assert.True(repository.MarkAsFailuresCalled);
    }

    // ── HandleResults — partial failures ─────────────────────────────────

    [Fact]
    public async Task TryPublishEventsAsync_PartiallyFailedEvents_CallsMarkAsPartialFailuresAsync()
    {
        var repository = new SpyRepository();
        var worker = BuildWorker([new PartiallyFailingPublisher()], repository);

        await worker.TryPublishEventsAsync(new Queue<IEventEnvelope>([new StubEnvelope()]), CancellationToken.None);

        Assert.True(repository.MarkAsPartialFailuresCalled);
    }

    // ── HandleResults — failure log ───────────────────────────────────────

    [Fact]
    public async Task TryPublishEventsAsync_FailureLog_CallsSaveFailuresAsync()
    {
        var repository = new SpyRepository();
        var worker = BuildWorker([new FailingPublisher()], repository);

        await worker.TryPublishEventsAsync(new Queue<IEventEnvelope>([new StubEnvelope()]), CancellationToken.None);

        Assert.True(repository.SaveFailuresCalled);
    }

    // ── Helpers ───────────────────────────────────────────────────────────

    private static EventServiceWorker BuildWorker(
        IEnumerable<IEventPublisher> publishers,
        IEventOutboxRepository? repository = null)
    {
        var factory = new StubRepositoryFactory(repository ?? new SpyRepository());
        return new EventServiceWorker(
            publishers,
            factory,
            new AlwaysMatchStubMapping(),
            NullLogger<EventServiceWorker>.Instance);
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    private sealed class StubEnvelope : IEventEnvelope
    {
        public StubEnvelope(long outboxId = 0) => OutboxId = outboxId;
        public Guid EventId { get; } = Guid.NewGuid();
        public long OutboxId { get; }
        public string CorrelationId { get; } = string.Empty;
        public string EventType { get; } = "TestEvent";
        public EventMetadata Metadata { get; } = new();
        public BinaryData Payload { get; } = BinaryData.FromString("{}");
    }

    private sealed class AlwaysMatchStubMapping : IEventMapping
    {
        public IEnumerable<EventRoute> GetRoutes(string eventType) => [TestRoute];
        public IEnumerable<string> GetSubjects(string eventType) => ["subject"];
    }

    private sealed class StubRepositoryFactory : IEventOutboxRepositoryFactory
    {
        private readonly IEventOutboxRepository _repository;
        public StubRepositoryFactory(IEventOutboxRepository repository) => _repository = repository;
        public IEventOutboxRepository Create() => _repository;
    }

    private sealed class SpyRepository : IEventOutboxRepository
    {
        public bool HandledPublishedCalled { get; private set; }
        public List<long> HandledPublishedIds { get; } = [];
        public bool MarkAsFailuresCalled { get; private set; }
        public bool MarkAsPartialFailuresCalled { get; private set; }
        public bool SaveFailuresCalled { get; private set; }

        public void AddEvent<T>(T evt) where T : EventOutbox { }
        public void AddEvents<T>(IEnumerable<T> events) where T : EventOutbox { }
        public Task RemoveAsync(IEnumerable<long> outboxIds, CancellationToken ct) => Task.CompletedTask;
        public Task MarkAsSuccessAsync(IEnumerable<long> outboxIds, CancellationToken ct) => Task.CompletedTask;

        public Task HandledPublishedAsync(IEnumerable<long> outboxIds, CancellationToken ct)
        {
            HandledPublishedCalled = true;
            HandledPublishedIds.AddRange(outboxIds);
            return Task.CompletedTask;
        }

        public Task MarkAsFailuresAsync(IEnumerable<long> outboxIds, CancellationToken ct)
        {
            MarkAsFailuresCalled = true;
            return Task.CompletedTask;
        }

        public Task MarkAsPartialFailuresAsync(IEnumerable<long> outboxIds, CancellationToken ct)
        {
            MarkAsPartialFailuresCalled = true;
            return Task.CompletedTask;
        }

        public Task SaveFailuresAsync(IEnumerable<EventOutboxFailure> failures, CancellationToken ct)
        {
            SaveFailuresCalled = true;
            return Task.CompletedTask;
        }
    }

    // Publishers that produce specific result patterns

    private sealed class CompletingPublisher : IEventPublisher
    {
        public bool CanPublish(EventRoute route) => route.Type == "Test";

        public Task TryPublishAsync(Dictionary<EventRoute, Queue<RoutedEventEnvelope>> events, IEventPublisherResultBuilder resultBuilder, CancellationToken ct)
        {
            foreach (var (_, queue) in events)
                while (queue.TryDequeue(out var e))
                    resultBuilder.AddCompleted(e.Envelope);
            return Task.CompletedTask;
        }
    }

    private sealed class FailingPublisher : IEventPublisher
    {
        public bool CanPublish(EventRoute route) => route.Type == "Test";

        public Task TryPublishAsync(Dictionary<EventRoute, Queue<RoutedEventEnvelope>> events, IEventPublisherResultBuilder resultBuilder, CancellationToken ct)
        {
            foreach (var (route, queue) in events)
                while (queue.TryDequeue(out var e))
                    resultBuilder.AddInternalPublisherFailuer(e.Envelope, route.Path);
            return Task.CompletedTask;
        }
    }

    private sealed class PartiallyFailingPublisher : IEventPublisher
    {
        public bool CanPublish(EventRoute route) => route.Type == "Test";

        public Task TryPublishAsync(Dictionary<EventRoute, Queue<RoutedEventEnvelope>> events, IEventPublisherResultBuilder resultBuilder, CancellationToken ct)
        {
            foreach (var (route, queue) in events)
                while (queue.TryDequeue(out var e))
                {
                    resultBuilder.AddCompleted(e.Envelope);
                    resultBuilder.AddInternalPublisherFailuer(e.Envelope, route.Path);
                }
            return Task.CompletedTask;
        }
    }

    private sealed class ThrowingPublisher : IEventPublisher
    {
        public bool CanPublish(EventRoute route) => route.Type == "Test";

        public Task TryPublishAsync(Dictionary<EventRoute, Queue<RoutedEventEnvelope>> events, IEventPublisherResultBuilder resultBuilder, CancellationToken ct)
            => throw new InvalidOperationException("Publisher failure.");
    }
}
