namespace Comharte.Kernel.Tests.Unit.Infrastructure.EventServices;

public class EventServiceTests
{
    // ── SaveEventsAsync — persistence ─────────────────────────────────────

    [Fact]
    public async Task SaveEventsAsync_PersistEventsTrue_CallsAddEvent()
    {
        var repository = new SpyRepository();
        var service = BuildService(EventServiceMode.WORKER, repository);

        await service.SaveEventsAsync(SingleEventQueue(), CancellationToken.None);

        Assert.True(repository.AddEventCalled);
    }

    [Fact]
    public async Task SaveEventsAsync_PersistEventsFalse_DoesNotCallAddEvent()
    {
        var repository = new SpyRepository();
        var service = BuildService(EventServiceMode.SERVER_WITHOUT_OUTBOX, repository);

        await service.SaveEventsAsync(SingleEventQueue(), CancellationToken.None);

        Assert.False(repository.AddEventCalled);
    }

    // ── SaveEventsAsync — publish queue ───────────────────────────────────

    [Fact]
    public async Task SaveEventsAsync_PublishEventsTrue_EventsAvailableForPublish()
    {
        var worker = new SpyWorker();
        var service = BuildService(EventServiceMode.SERVER, new SpyRepository(), worker);

        await service.SaveEventsAsync(SingleEventQueue(), CancellationToken.None);
        await service.PublishAsync(CancellationToken.None);

        Assert.Equal(1, worker.ReceivedQueueCount);
    }

    [Fact]
    public async Task SaveEventsAsync_PublishEventsFalse_NoEventsPassedToWorker()
    {
        var worker = new SpyWorker();
        var service = BuildService(EventServiceMode.WORKER, new SpyRepository(), worker);

        await service.SaveEventsAsync(SingleEventQueue(), CancellationToken.None);
        await service.PublishAsync(CancellationToken.None);

        Assert.Equal(0, worker.ReceivedQueueCount);
    }

    [Fact]
    public async Task SaveEventsAsync_MultipleEvents_AllEnqueuedForPublish()
    {
        var worker = new SpyWorker();
        var service = BuildService(EventServiceMode.SERVER, new SpyRepository(), worker);
        var events = new Queue<object>([new object(), new object(), new object()]);

        await service.SaveEventsAsync(events, CancellationToken.None);
        await service.PublishAsync(CancellationToken.None);

        Assert.Equal(3, worker.ReceivedQueueCount);
    }

    // ── PublishAsync ──────────────────────────────────────────────────────

    [Fact]
    public async Task PublishAsync_DelegatesToWorker()
    {
        var worker = new SpyWorker();
        var service = BuildService(EventServiceMode.SERVER, new SpyRepository(), worker);

        await service.PublishAsync(CancellationToken.None);

        Assert.True(worker.PublishCalled);
    }

    // ── Helpers ───────────────────────────────────────────────────────────

    private static Queue<object> SingleEventQueue() => new([new object()]);

    private static EventService BuildService(
        EventServiceMode mode,
        IEventOutboxRepository repository,
        IEventServiceWorker? worker = null)
    {
        var options = new EventServiceOptions(o => o.ServiceMode = mode);
        return new EventService(
            worker ?? new SpyWorker(),
            repository,
            new StubMetadataProvider(),
            new StubIdentityProvider(),
            options);
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    private sealed class SpyWorker : IEventServiceWorker
    {
        public bool PublishCalled { get; private set; }
        public int ReceivedQueueCount { get; private set; }

        public Task<bool> TryPublishEventsAsync(Queue<IEventEnvelope> events, CancellationToken cancellationToken)
        {
            PublishCalled = true;
            ReceivedQueueCount = events.Count;
            return Task.FromResult(true);
        }
    }

    private sealed class SpyRepository : IEventOutboxRepository
    {
        public bool AddEventCalled { get; private set; }

        public void AddEvent<TEventOutbox>(TEventOutbox evt) where TEventOutbox : EventOutbox
            => AddEventCalled = true;

        public void AddEvents<TEventOutbox>(IEnumerable<TEventOutbox> events) where TEventOutbox : EventOutbox { }
        public Task SaveFailuresAsync(IEnumerable<EventOutboxFailure> failures, CancellationToken ct) => Task.CompletedTask;
        public Task HandledPublishedAsync(IEnumerable<long> outboxIds, CancellationToken ct) => Task.CompletedTask;
        public Task RemoveAsync(IEnumerable<long> outboxIds, CancellationToken ct) => Task.CompletedTask;
        public Task MarkAsSuccessAsync(IEnumerable<long> outboxIds, CancellationToken ct) => Task.CompletedTask;
        public Task MarkAsFailuresAsync(IEnumerable<long> outboxIds, CancellationToken ct) => Task.CompletedTask;
        public Task MarkAsPartialFailuresAsync(IEnumerable<long> outboxIds, CancellationToken ct) => Task.CompletedTask;
    }

    private sealed class StubMetadataProvider : IExecutionMetadataProvider
    {
        private readonly StubMetadata _metadata = new();

        public IExecutionMetadata Initialize(ExecutionMetadataInitializationRequest request) => _metadata;
        public IExecutionMetadata GetCurrent() => _metadata;
        public void ThrowIfNotInitialized() { }

        private sealed class StubMetadata : IExecutionMetadata
        {
            public string RequestId => "req-id";
            public string CorrelationId => "corr-id";
            public string CausationId => "caus-id";
            public string Protocol => "protocol";
            public string RequestType => "request-type";

            public StringValues this[string key] => throw new KeyNotFoundException();
            public IEnumerable<string> Keys => [];
            public IEnumerable<StringValues> Values => [];
            public int Count => 0;
            public bool ContainsKey(string key) => false;
            public bool TryGetValue(string key, out StringValues value) { value = default; return false; }
            public IEnumerator<KeyValuePair<string, StringValues>> GetEnumerator() => Enumerable.Empty<KeyValuePair<string, StringValues>>().GetEnumerator();
            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        }
    }

    private sealed class StubIdentityProvider : IIdentityProvider
    {
        private readonly StubIdentity _identity = new();

        public IIdentity GetIdentity() => _identity;
        public void Authenticate(ClaimsPrincipal claimsPrincipal) { }
        public bool TryAuthenticate(ClaimsPrincipal claimsPrincipal) => true;
        public IIdentity AuthenticateSystem() => _identity;
        public IIdentity AuthenticateAnonymous() => _identity;
        public void ThrowIfNotConfigured() { }

        private sealed class StubIdentity : IIdentity
        {
            public bool IsAuthenticated => true;
            public IdentityType IdentityType => IdentityType.SYSTEM;
            public Guid GlobalId { get; } = Guid.NewGuid();

            public StringValues this[string key] => throw new KeyNotFoundException();
            public IEnumerable<string> Keys => [];
            public IEnumerable<StringValues> Values => [];
            public int Count => 0;
            public bool ContainsKey(string key) => false;
            public bool TryGetValue(string key, out StringValues value) { value = default; return false; }
            public IEnumerator<KeyValuePair<string, StringValues>> GetEnumerator() => Enumerable.Empty<KeyValuePair<string, StringValues>>().GetEnumerator();
            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        }
    }
}
