namespace Comharte.Kernel.Tests.Unit.Application;

public class ApplicationEventStoreTests
{
    private sealed class OrderPlaced : IEvent { }
    private sealed class OrderShipped : IEvent { }

    // ── TryDequeue — empty store ───────────────────────────────────────────

    [Fact]
    public void TryDequeue_EmptyStore_ReturnsFalse()
    {
        var store = new ApplicationEventStore();
        Assert.False(store.TryDequeue(out _));
    }

    [Fact]
    public void TryDequeue_EmptyStore_OutIsNull()
    {
        var store = new ApplicationEventStore();
        store.TryDequeue(out var result);
        Assert.Null(result);
    }

    // ── Enqueue / TryDequeue — basic round-trip ───────────────────────────

    [Fact]
    public void TryDequeue_AfterEnqueue_ReturnsTrueAndEvent()
    {
        var store = new ApplicationEventStore();
        var evt = new OrderPlaced();
        store.Enqueue(evt);
        var found = store.TryDequeue(out var result);
        Assert.True(found);
        Assert.Same(evt, result);
    }

    [Fact]
    public void TryDequeue_AfterDequeue_StoreIsEmpty()
    {
        var store = new ApplicationEventStore();
        store.Enqueue(new OrderPlaced());
        store.TryDequeue(out _);
        Assert.False(store.TryDequeue(out _));
    }

    // ── Priority ordering ─────────────────────────────────────────────────

    [Fact]
    public void TryDequeue_HighPriorityDequeuesBeforeDefault()
    {
        var store = new ApplicationEventStore();
        var defaultEvt = new OrderPlaced();
        var highEvt = new OrderShipped();
        store.Enqueue(defaultEvt, EventStoreBase.PriorityDefault);
        store.Enqueue(highEvt, EventStoreBase.PriorityHigh);
        store.TryDequeue(out var first);
        Assert.Same(highEvt, first);
    }

    [Fact]
    public void TryDequeue_DefaultPriorityDequeuesBeforeLast()
    {
        var store = new ApplicationEventStore();
        var lastEvt = new OrderPlaced();
        var defaultEvt = new OrderShipped();
        store.Enqueue(lastEvt, EventStoreBase.PriorityLast);
        store.Enqueue(defaultEvt, EventStoreBase.PriorityDefault);
        store.TryDequeue(out var first);
        Assert.Same(defaultEvt, first);
    }

    [Fact]
    public void TryDequeue_HighBeforeDefaultBeforeLast()
    {
        var store = new ApplicationEventStore();
        var high = new OrderPlaced();
        var def = new OrderPlaced();
        var last = new OrderPlaced();
        store.Enqueue(last, EventStoreBase.PriorityLast);
        store.Enqueue(def, EventStoreBase.PriorityDefault);
        store.Enqueue(high, EventStoreBase.PriorityHigh);

        store.TryDequeue(out var first);
        store.TryDequeue(out var second);
        store.TryDequeue(out var third);

        Assert.Same(high, first);
        Assert.Same(def, second);
        Assert.Same(last, third);
    }

    // ── FIFO within same priority ──────────────────────────────────────────

    [Fact]
    public void TryDequeue_SamePriority_PreservesFifoOrder()
    {
        var store = new ApplicationEventStore();
        var first = new OrderPlaced();
        var second = new OrderShipped();
        store.Enqueue(first);
        store.Enqueue(second);

        store.TryDequeue(out var r1);
        store.TryDequeue(out var r2);

        Assert.Same(first, r1);
        Assert.Same(second, r2);
    }

    // ── Interface contracts ───────────────────────────────────────────────

    [Fact]
    public void ApplicationEventStore_ImplementsProducerInterface()
    {
        Assert.IsAssignableFrom<IApplicationEventStoreProducer>(new ApplicationEventStore());
    }

    [Fact]
    public void ApplicationEventStore_ImplementsConsumerInterface()
    {
        Assert.IsAssignableFrom<IApplicationEventStoreConsumer>(new ApplicationEventStore());
    }
}
