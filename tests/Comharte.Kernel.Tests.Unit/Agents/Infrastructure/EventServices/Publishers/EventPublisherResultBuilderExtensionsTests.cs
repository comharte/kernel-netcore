namespace Comharte.Kernel.Tests.Unit.Infrastructure.EventServices.Publishers;

public class EventPublisherResultBuilderExtensionsTests
{
    [Fact]
    public void AddRouteNotFoundFailuer_AddsFailureWithCorrectReason()
    {
        var builder = new EventPublisherResultBuilder();
        builder.AddRouteNotFoundFailuer(new StubEventIdentifier());

        var result = builder.Build();

        Assert.Single(result.Failuers);
        Assert.Equal(EventPublisherFailuer.WellKnownReasons.ROUTE_NOT_FOUND, result.Failuers.First().Reason);
    }

    [Fact]
    public void AddSubjectNotFoundFailuer_AddsFailureWithCorrectReason()
    {
        var builder = new EventPublisherResultBuilder();
        builder.AddSubjectNotFoundFailuer(new StubEventIdentifier());

        var result = builder.Build();

        Assert.Single(result.Failuers);
        Assert.Equal(EventPublisherFailuer.WellKnownReasons.SUBJECT_NOT_FOUND, result.Failuers.First().Reason);
    }

    [Fact]
    public void AddInternalPublisherFailuer_AddsFailureWithCorrectReason()
    {
        var builder = new EventPublisherResultBuilder();
        builder.AddInternalPublisherFailuer(new StubEventIdentifier());

        var result = builder.Build();

        Assert.Single(result.Failuers);
        Assert.Equal(EventPublisherFailuer.WellKnownReasons.INTERNAL_PUBLISHER_ERROR, result.Failuers.First().Reason);
    }

    [Fact]
    public void AddInternalPublisherFailuer_WithPath_SetsPathDetails()
    {
        var builder = new EventPublisherResultBuilder();
        builder.AddInternalPublisherFailuer(new StubEventIdentifier(), "my-queue");

        var result = builder.Build();

        Assert.Equal("my-queue", result.Failuers.First().PathDetails);
    }

    [Fact]
    public void AddInternalPublisherFailuers_Plural_AddsOneFailurePerIdentifier()
    {
        var ids = new[] { new StubEventIdentifier(), new StubEventIdentifier(), new StubEventIdentifier() };
        var builder = new EventPublisherResultBuilder();
        builder.AddInternalPublisherFailuers(ids);

        var result = builder.Build();

        Assert.Equal(3, result.Failuers.Count);
    }

    [Fact]
    public void AddCompleted_Plural_AddsOneCompletedPerIdentifier()
    {
        var ids = new IEventIdentifier[] { new StubEventIdentifier(), new StubEventIdentifier() };
        var builder = new EventPublisherResultBuilder();
        builder.AddCompleted(ids);

        var result = builder.Build();

        Assert.Equal(2, result.Completed.Count);
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    private sealed class StubEventIdentifier : IEventIdentifier
    {
        public Guid EventId { get; } = Guid.NewGuid();
        public long OutboxId { get; } = 0;
    }
}
