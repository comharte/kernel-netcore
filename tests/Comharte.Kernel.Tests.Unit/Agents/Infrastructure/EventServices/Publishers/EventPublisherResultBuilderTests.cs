namespace Comharte.Kernel.Tests.Unit.Infrastructure.EventServices.Publishers;

public class EventPublisherResultBuilderTests
{
    // ── Build contents ────────────────────────────────────────────────────

    [Fact]
    public void Build_NoEvents_AllCollectionsEmpty()
    {
        var result = new EventPublisherResultBuilder().Build();

        Assert.Empty(result.Completed);
        Assert.Empty(result.Failed);
        Assert.Empty(result.PartiallyFailed);
        Assert.Empty(result.Failuers);
    }

    [Fact]
    public void Build_CompletedOnly_EventInCompleted_NotInFailedOrPartial()
    {
        var id = new StubEventIdentifier();
        var builder = new EventPublisherResultBuilder();
        builder.AddCompleted(id);

        var result = builder.Build();

        Assert.Contains(id, result.Completed);
        Assert.Empty(result.Failed);
        Assert.Empty(result.PartiallyFailed);
    }

    [Fact]
    public void Build_FailedOnly_EventInFailed_NotInCompletedOrPartial()
    {
        var id = new StubEventIdentifier();
        var builder = new EventPublisherResultBuilder();
        builder.AddFailuer(new EventPublisherFailuer(id, EventPublisherFailuer.WellKnownReasons.INTERNAL_PUBLISHER_ERROR));

        var result = builder.Build();

        Assert.Empty(result.Completed);
        Assert.Contains(id, result.Failed);
        Assert.Empty(result.PartiallyFailed);
    }

    [Fact]
    public void Build_CompletedAndFailed_SameEvent_EventInPartiallyFailed_NotInCompletedOrFailed()
    {
        var id = new StubEventIdentifier();
        var builder = new EventPublisherResultBuilder();
        builder.AddCompleted(id);
        builder.AddFailuer(new EventPublisherFailuer(id, EventPublisherFailuer.WellKnownReasons.INTERNAL_PUBLISHER_ERROR));

        var result = builder.Build();

        Assert.Empty(result.Completed);
        Assert.Empty(result.Failed);
        Assert.Contains(id, result.PartiallyFailed);
    }

    [Fact]
    public void Build_Failuers_ContainsAllAddedFailures()
    {
        var builder = new EventPublisherResultBuilder();
        builder.AddFailuer(new EventPublisherFailuer(new StubEventIdentifier(), EventPublisherFailuer.WellKnownReasons.ROUTE_NOT_FOUND));
        builder.AddFailuer(new EventPublisherFailuer(new StubEventIdentifier(), EventPublisherFailuer.WellKnownReasons.SUBJECT_NOT_FOUND));

        var result = builder.Build();

        Assert.Equal(2, result.Failuers.Count);
    }

    [Fact]
    public void Build_AddFailuers_Plural_AllRecorded()
    {
        var builder = new EventPublisherResultBuilder();
        var failures = Enumerable.Range(0, 3)
            .Select(_ => new EventPublisherFailuer(new StubEventIdentifier(), EventPublisherFailuer.WellKnownReasons.INTERNAL_PUBLISHER_ERROR))
            .ToList();
        builder.AddFailuers(failures);

        var result = builder.Build();

        Assert.Equal(3, result.Failuers.Count);
    }

    // ── Build idempotency ─────────────────────────────────────────────────

    [Fact]
    public void Build_CalledTwice_ReturnsSameInstance()
    {
        var builder = new EventPublisherResultBuilder();

        Assert.Same(builder.Build(), builder.Build());
    }

    // ── Guard after Build ─────────────────────────────────────────────────

    [Fact]
    public void AddCompleted_AfterBuild_ThrowsInternalServiceException()
    {
        var builder = new EventPublisherResultBuilder();
        builder.Build();

        Assert.Throws<InternalServiceException>(() => builder.AddCompleted(new StubEventIdentifier()));
    }

    [Fact]
    public void AddFailuer_AfterBuild_ThrowsInternalServiceException()
    {
        var builder = new EventPublisherResultBuilder();
        builder.Build();

        Assert.Throws<InternalServiceException>(() =>
            builder.AddFailuer(new EventPublisherFailuer(new StubEventIdentifier(), EventPublisherFailuer.WellKnownReasons.ROUTE_NOT_FOUND)));
    }

    [Fact]
    public void AddFailuers_AfterBuild_ThrowsInternalServiceException()
    {
        var builder = new EventPublisherResultBuilder();
        builder.Build();

        Assert.Throws<InternalServiceException>(() =>
            builder.AddFailuers([new EventPublisherFailuer(new StubEventIdentifier(), EventPublisherFailuer.WellKnownReasons.ROUTE_NOT_FOUND)]));
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    private sealed class StubEventIdentifier : IEventIdentifier
    {
        public Guid EventId { get; } = Guid.NewGuid();
        public long OutboxId { get; } = 0;
    }
}
