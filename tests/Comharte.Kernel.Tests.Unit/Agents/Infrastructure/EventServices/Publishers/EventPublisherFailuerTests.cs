namespace Comharte.Kernel.Tests.Unit.Infrastructure.EventServices.Publishers;

public class EventPublisherFailuerTests
{
    [Fact]
    public void Constructor_SetsEventIdentifier()
    {
        var id = new StubEventIdentifier();
        var failure = new EventPublisherFailuer(id, EventPublisherFailuer.WellKnownReasons.ROUTE_NOT_FOUND);

        Assert.Same(id, failure.EventIdentifier);
    }

    [Fact]
    public void Constructor_SetsReason()
    {
        var failure = new EventPublisherFailuer(new StubEventIdentifier(), EventPublisherFailuer.WellKnownReasons.SUBJECT_NOT_FOUND);

        Assert.Equal(EventPublisherFailuer.WellKnownReasons.SUBJECT_NOT_FOUND, failure.Reason);
    }

    [Fact]
    public void Constructor_WithoutPath_PathDetailsIsNull()
    {
        var failure = new EventPublisherFailuer(new StubEventIdentifier(), EventPublisherFailuer.WellKnownReasons.ROUTE_NOT_FOUND);

        Assert.Null(failure.PathDetails);
    }

    [Fact]
    public void Constructor_WithPath_SetsPathDetails()
    {
        var failure = new EventPublisherFailuer(new StubEventIdentifier(), EventPublisherFailuer.WellKnownReasons.INTERNAL_PUBLISHER_ERROR, "my-queue");

        Assert.Equal("my-queue", failure.PathDetails);
    }

    [Fact]
    public void WellKnownReasons_RouteNotFound_ValueMatchesName()
    {
        Assert.Equal("ROUTE_NOT_FOUND", EventPublisherFailuer.WellKnownReasons.ROUTE_NOT_FOUND);
    }

    [Fact]
    public void WellKnownReasons_SubjectNotFound_ValueMatchesName()
    {
        Assert.Equal("SUBJECT_NOT_FOUND", EventPublisherFailuer.WellKnownReasons.SUBJECT_NOT_FOUND);
    }

    [Fact]
    public void WellKnownReasons_InternalPublisherError_ValueMatchesName()
    {
        Assert.Equal("INTERNAL_PUBLISHER_ERROR", EventPublisherFailuer.WellKnownReasons.INTERNAL_PUBLISHER_ERROR);
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    private sealed class StubEventIdentifier : IEventIdentifier
    {
        public Guid EventId { get; } = Guid.NewGuid();
        public long OutboxId { get; } = 0;
    }
}
