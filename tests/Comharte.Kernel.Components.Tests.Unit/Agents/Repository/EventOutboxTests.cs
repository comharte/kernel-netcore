namespace Comharte.Kernel.Components.Tests.Unit.Agents.Repository;

public class EventOutboxTests
{
    private static EventOutbox CreateOutbox()
        => new EventOutbox(eventType: "test.event", correlationId: "test", metadata: null, payload: BinaryData.FromString("{}"));

    [Fact]
    public void Constructor_SetsStatus_ToEnqueued()
    {
        var outbox = CreateOutbox();

        Assert.Equal(EventOutbox.Status.Enqueued, outbox.ProcessStatusRef);
    }

    [Fact]
    public void Constructor_SetsProcessFailures_ToZero()
    {
        var outbox = CreateOutbox();

        Assert.Equal(0, outbox.ProcessFailures);
    }

    [Fact]
    public void Constructor_SetsProcessId_ToEmpty()
    {
        var outbox = CreateOutbox();

        Assert.Equal(Guid.Empty, outbox.ProcessId);
    }

    [Fact]
    public void Constructor_WithExplicitEventId_UsesProvidedId()
    {
        var eventId = Guid.NewGuid();
        var outbox = new EventOutbox(eventId, eventType: "test.event", correlationId: "test", metadata: null, payload: BinaryData.FromString("{}"));

        Assert.Equal(eventId, outbox.EventId);
    }

    [Fact]
    public void Constructor_WithoutEventId_GeneratesNewGuid()
    {
        var outbox = CreateOutbox();

        Assert.NotEqual(Guid.Empty, outbox.EventId);
    }

    [Fact]
    public void MarkAsPending_SetsStatus_ToPending()
    {
        var outbox = CreateOutbox();

        outbox.MarkAsPending(Guid.NewGuid());

        Assert.Equal(EventOutbox.Status.Pending, outbox.ProcessStatusRef);
    }

    [Fact]
    public void MarkAsPending_SetsProcessId()
    {
        var outbox = CreateOutbox();
        var processId = Guid.NewGuid();

        outbox.MarkAsPending(processId);

        Assert.Equal(processId, outbox.ProcessId);
    }

    [Fact]
    public void MarkAsSuccess_SetsStatus_ToSuccess()
    {
        var outbox = CreateOutbox();

        outbox.MarkAsSuccess();

        Assert.Equal(EventOutbox.Status.Success, outbox.ProcessStatusRef);
    }

    [Fact]
    public void MarkAsFailure_SetsStatus_ToFailure()
    {
        var outbox = CreateOutbox();

        outbox.MarkAsFailure();

        Assert.Equal(EventOutbox.Status.Failure, outbox.ProcessStatusRef);
    }

    [Fact]
    public void MarkAsFailure_IncrementsProcessFailures()
    {
        var outbox = CreateOutbox();

        outbox.MarkAsFailure();

        Assert.Equal(1, outbox.ProcessFailures);
    }

    [Fact]
    public void MarkAsFailure_CalledMultipleTimes_AccumulatesFailureCount()
    {
        var outbox = CreateOutbox();

        outbox.MarkAsFailure();
        outbox.MarkAsFailure();
        outbox.MarkAsFailure();

        Assert.Equal(3, outbox.ProcessFailures);
    }
}
