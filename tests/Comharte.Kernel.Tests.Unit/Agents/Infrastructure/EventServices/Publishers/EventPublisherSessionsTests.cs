namespace Comharte.Kernel.Tests.Unit.Infrastructure.EventServices.Publishers;

public class EventPublisherSessionsTests
{
    private static readonly EventRoute TestRoute = new() { Type = "Test", Path = "queue" };

    // ── Fan-out ───────────────────────────────────────────────────────────

    [Fact]
    public async Task PublishAsyc_TwoPublishersMatchingSameRoute_BothReceiveEvent()
    {
        var pub1 = new SpyPublisher(TestRoute);
        var pub2 = new SpyPublisher(TestRoute);
        var sessions = new EventPublisherSessions(
            [pub1, pub2],
            new Queue<IEventEnvelope>([new StubEnvelope()]),
            new StubMapping([TestRoute], ["subject"]));

        await sessions.PublishAsyc(CancellationToken.None);

        Assert.True(pub1.ReceivedEvents);
        Assert.True(pub2.ReceivedEvents);
    }

    [Fact]
    public async Task PublishAsyc_PublisherDoesNotClaimRoute_DoesNotReceiveEvent()
    {
        var pub = new SpyPublisher(new EventRoute { Type = "Other", Path = "other" });
        var sessions = new EventPublisherSessions(
            [pub],
            new Queue<IEventEnvelope>([new StubEnvelope()]),
            new StubMapping([TestRoute], ["subject"]));

        await sessions.PublishAsyc(CancellationToken.None);

        Assert.False(pub.ReceivedEvents);
    }

    // ── Failure routing ───────────────────────────────────────────────────

    [Fact]
    public async Task PublishAsyc_NoMatchingPublisher_RecordsRouteNotFoundFailure()
    {
        var sessions = new EventPublisherSessions(
            [],
            new Queue<IEventEnvelope>([new StubEnvelope()]),
            new StubMapping([TestRoute], ["subject"]));

        var result = await sessions.PublishAsyc(CancellationToken.None);

        Assert.Single(result.Failuers);
        Assert.Equal(EventPublisherFailuer.WellKnownReasons.ROUTE_NOT_FOUND, result.Failuers.First().Reason);
    }

    [Fact]
    public async Task PublishAsyc_MatchingPublisherNoSubjects_RecordsSubjectNotFoundFailure()
    {
        var sessions = new EventPublisherSessions(
            [new SpyPublisher(TestRoute)],
            new Queue<IEventEnvelope>([new StubEnvelope()]),
            new StubMapping([TestRoute], []));

        var result = await sessions.PublishAsyc(CancellationToken.None);

        Assert.Single(result.Failuers);
        Assert.Equal(EventPublisherFailuer.WellKnownReasons.SUBJECT_NOT_FOUND, result.Failuers.First().Reason);
    }

    // ── Empty queue ───────────────────────────────────────────────────────

    [Fact]
    public async Task PublishAsyc_EmptyQueue_ReturnsEmptyResult()
    {
        var sessions = new EventPublisherSessions(
            [],
            new Queue<IEventEnvelope>(),
            new StubMapping([], []));

        var result = await sessions.PublishAsyc(CancellationToken.None);

        Assert.Empty(result.Completed);
        Assert.Empty(result.Failed);
        Assert.Empty(result.Failuers);
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    private sealed class StubEnvelope : IEventEnvelope
    {
        public Guid EventId { get; } = Guid.NewGuid();
        public long OutboxId { get; } = 0;
        public string CorrelationId { get; } = string.Empty;
        public string EventType { get; } = "TestEvent";
        public EventMetadata Metadata { get; } = new();
        public BinaryData Payload { get; } = BinaryData.FromString("{}");
    }

    private sealed class StubMapping : IEventMapping
    {
        private readonly IEnumerable<EventRoute> _routes;
        private readonly IEnumerable<string> _subjects;

        public StubMapping(IEnumerable<EventRoute> routes, IEnumerable<string> subjects)
        {
            _routes = routes;
            _subjects = subjects;
        }

        public IEnumerable<EventRoute> GetRoutes(string eventType) => _routes;
        public IEnumerable<string> GetSubjects(string eventType) => _subjects;
    }

    private sealed class SpyPublisher : IEventPublisher
    {
        private readonly EventRoute _claimedRoute;

        public SpyPublisher(EventRoute claimedRoute) => _claimedRoute = claimedRoute;

        public bool ReceivedEvents { get; private set; }

        public bool CanPublish(EventRoute route) => route == _claimedRoute;

        public Task TryPublishAsync(Dictionary<EventRoute, Queue<RoutedEventEnvelope>> events, IEventPublisherResultBuilder resultBuilder, CancellationToken cancellationToken)
        {
            ReceivedEvents = events.Count > 0;
            return Task.CompletedTask;
        }
    }
}
