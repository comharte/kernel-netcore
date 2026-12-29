namespace Comharte.Kernel.Tests.Unit.Infrastructure.EventServices;

public class EventServiceOptionsTests
{
    [Fact]
    public void WorkerMode_OutboxInitialStatusId_IsEnqueued()
    {
        var options = new EventServiceOptions(o => o.ServiceMode = EventServiceMode.WORKER);

        Assert.Equal(EventOutbox.Status.Enqueued, options.OutboxInitialStatusId);
    }

    [Fact]
    public void WorkerMode_PersistEvents_IsTrue()
    {
        var options = new EventServiceOptions(o => o.ServiceMode = EventServiceMode.WORKER);

        Assert.True(options.PersistEvents);
    }

    [Fact]
    public void WorkerMode_PublishEvents_IsFalse()
    {
        var options = new EventServiceOptions(o => o.ServiceMode = EventServiceMode.WORKER);

        Assert.False(options.PublishEvents);
    }

    [Fact]
    public void ServerMode_OutboxInitialStatusId_IsPending()
    {
        var options = new EventServiceOptions(o => o.ServiceMode = EventServiceMode.SERVER);

        Assert.Equal(EventOutbox.Status.Pending, options.OutboxInitialStatusId);
    }

    [Fact]
    public void ServerMode_PersistEvents_IsTrue()
    {
        var options = new EventServiceOptions(o => o.ServiceMode = EventServiceMode.SERVER);

        Assert.True(options.PersistEvents);
    }

    [Fact]
    public void ServerMode_PublishEvents_IsTrue()
    {
        var options = new EventServiceOptions(o => o.ServiceMode = EventServiceMode.SERVER);

        Assert.True(options.PublishEvents);
    }

    [Fact]
    public void ServerWithoutOutboxMode_OutboxInitialStatusId_IsUndefined()
    {
        var options = new EventServiceOptions(o => o.ServiceMode = EventServiceMode.SERVER_WITHOUT_OUTBOX);

        Assert.Equal(EventOutbox.Status.Undefined, options.OutboxInitialStatusId);
    }

    [Fact]
    public void ServerWithoutOutboxMode_PersistEvents_IsFalse()
    {
        var options = new EventServiceOptions(o => o.ServiceMode = EventServiceMode.SERVER_WITHOUT_OUTBOX);

        Assert.False(options.PersistEvents);
    }

    [Fact]
    public void ServerWithoutOutboxMode_PublishEvents_IsTrue()
    {
        var options = new EventServiceOptions(o => o.ServiceMode = EventServiceMode.SERVER_WITHOUT_OUTBOX);

        Assert.True(options.PublishEvents);
    }

    [Fact]
    public void ServiceMode_SetAfterConstruction_ThrowsInternalServiceException()
    {
        var options = new EventServiceOptions(o => o.ServiceMode = EventServiceMode.SERVER);

        Assert.Throws<InternalServiceException>(() => options.ServiceMode = EventServiceMode.WORKER);
    }
}
