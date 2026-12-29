using System.Diagnostics.CodeAnalysis;

namespace Comharte.Kernel.Tests.Unit.Application.Orchestrators;

public class MessagingOrchestratorTests
{
    // ── SaveEventsAsync ───────────────────────────────────────────────────

    [Fact]
    public async Task SaveEventsAsync_DrainsBothApplicationEventsAndTrackerEvents()
    {
        var appEvent = new object();
        var trackerEvent = new object();
        var appStore = StubEventStore.With(appEvent);
        var tracker = StubTracker.With(StubEventStore.With(trackerEvent));
        var service = new SpyMessagingService();
        var orchestrator = new EventsOrchestrator(service, appStore, tracker);

        await orchestrator.SaveEventsAsync(CancellationToken.None);

        Assert.Contains(appEvent, service.SavedEvents);
        Assert.Contains(trackerEvent, service.SavedEvents);
    }

    [Fact]
    public async Task SaveEventsAsync_EmptyStores_PassesEmptyQueueToService()
    {
        var service = new SpyMessagingService();
        var orchestrator = new EventsOrchestrator(service, StubEventStore.Empty(), StubTracker.Empty());

        await orchestrator.SaveEventsAsync(CancellationToken.None);

        Assert.Empty(service.SavedEvents);
    }

    [Fact]
    public async Task SaveEventsAsync_MultipleTrackerStores_DrainedAll()
    {
        var e1 = new object();
        var e2 = new object();
        var tracker = StubTracker.With(StubEventStore.With(e1), StubEventStore.With(e2));
        var service = new SpyMessagingService();
        var orchestrator = new EventsOrchestrator(service, StubEventStore.Empty(), tracker);

        await orchestrator.SaveEventsAsync(CancellationToken.None);

        Assert.Contains(e1, service.SavedEvents);
        Assert.Contains(e2, service.SavedEvents);
    }

    [Fact]
    public async Task SaveEventsAsync_ApplicationEventsIncludedAfterTrackerEvents()
    {
        var trackerEvent = new object();
        var appEvent = new object();
        var tracker = StubTracker.With(StubEventStore.With(trackerEvent));
        var appStore = StubEventStore.With(appEvent);
        var service = new SpyMessagingService();
        var orchestrator = new EventsOrchestrator(service, appStore, tracker);

        await orchestrator.SaveEventsAsync(CancellationToken.None);

        Assert.Equal(2, service.SavedEvents.Count);
        Assert.Same(trackerEvent, service.SavedEvents[0]);
        Assert.Same(appEvent, service.SavedEvents[1]);
    }

    // ── PublishEventsAsync ────────────────────────────────────────────────

    [Fact]
    public async Task PublishEventsAsync_CallsPublishOnService()
    {
        var service = new SpyMessagingService();
        var orchestrator = new EventsOrchestrator(service, StubEventStore.Empty(), StubTracker.Empty());

        await orchestrator.PublishEventsAsync(CancellationToken.None);

        Assert.True(service.PublishCalled);
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    private sealed class SpyMessagingService : IEventService
    {
        public List<object> SavedEvents { get; } = [];
        public bool PublishCalled { get; private set; }

        public Task SaveEventsAsync(Queue<object> events, CancellationToken cancellationToken)
        {
            while (events.TryDequeue(out var e))
                SavedEvents.Add(e);
            return Task.CompletedTask;
        }

        public Task PublishAsync(CancellationToken cancellationToken)
        {
            PublishCalled = true;
            return Task.CompletedTask;
        }
    }

    private sealed class StubEventStore : IApplicationEventStoreConsumer
    {
        private readonly Queue<object> _events;

        private StubEventStore(Queue<object> events) => _events = events;

        public static StubEventStore Empty() => new(new Queue<object>());
        public static StubEventStore With(params object[] events) => new(new Queue<object>(events));

        public bool TryDequeue([MaybeNullWhen(false)] out object eventData)
            => _events.TryDequeue(out eventData);
    }

    private sealed class StubTrackerEventStore : IEventStoreConsumer
    {
        private readonly Queue<object> _events;

        public StubTrackerEventStore(Queue<object> events) => _events = events;

        public bool TryDequeue([MaybeNullWhen(false)] out object eventData)
            => _events.TryDequeue(out eventData);
    }

    private sealed class StubTracker : IEntityTracker
    {
        private readonly List<IEventStoreConsumer> _stores;

        private StubTracker(List<IEventStoreConsumer> stores) => _stores = stores;

        public static StubTracker Empty() => new([]);
        public static StubTracker With(params StubEventStore[] stores)
            => new(stores.Cast<IEventStoreConsumer>().ToList());

        public void TrackEntity(object entity) { }
        public IEnumerable<object> GetCreatedEntities() => [];
        public IEnumerable<object> GetModifiedEntities() => [];
        public IEnumerable<object> GetDeletedEntities() => [];
        public IEnumerable<T> GetTrackedEntities<T>() where T : class => _stores.OfType<T>();
    }
}
