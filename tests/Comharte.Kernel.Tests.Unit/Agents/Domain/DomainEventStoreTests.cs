namespace Comharte.Kernel.Tests.Unit.Domain;

public class DomainEventStoreTests
{
    private sealed class TestEvent : IEvent { }
    private sealed class OtherEvent : IEvent { }

    // ── TryDequeue — empty store ──────────────────────────────────────

    [Fact]
    public void TryDequeue_EmptyStore_ReturnsFalse()
    {
        var store = new DomainEventStore();
        Assert.False(store.TryDequeue(out _));
    }

    [Fact]
    public void TryDequeue_EmptyStore_OutIsNull()
    {
        var store = new DomainEventStore();
        store.TryDequeue(out var result);
        Assert.Null(result);
    }

    // ── EnqueueEvent / TryDequeue — basic round-trip ─────────────────

    [Fact]
    public void TryDequeue_AfterEnqueue_ReturnsTrueAndEvent()
    {
        var store = new DomainEventStore();
        var evt = new TestEvent();
        store.EnqueueEvent(evt);
        var found = store.TryDequeue(out var result);
        Assert.True(found);
        Assert.Same(evt, result);
    }

    [Fact]
    public void TryDequeue_AfterDequeue_StoreIsEmpty()
    {
        var store = new DomainEventStore();
        store.EnqueueEvent(new TestEvent());
        store.TryDequeue(out _);
        Assert.False(store.TryDequeue(out _));
    }

    // ── Priority ordering ──────────────────────────────────────────────────

    [Fact]
    public void TryDequeue_HighPriorityDequeuesBeforeDefault()
    {
        var store = new DomainEventStore();
        var defaultEvt = new TestEvent();
        var highEvt = new OtherEvent();
        store.EnqueueEvent(defaultEvt, OrderPriority.DEFAULT);
        store.EnqueueEvent(highEvt, OrderPriority.HIGH);
        store.TryDequeue(out var first);
        Assert.Same(highEvt, first);
    }

    [Fact]
    public void TryDequeue_DefaultPriorityDequeuesBeforeLast()
    {
        var store = new DomainEventStore();
        var lastEvt = new TestEvent();
        var defaultEvt = new OtherEvent();
        store.EnqueueEvent(lastEvt, OrderPriority.LAST);
        store.EnqueueEvent(defaultEvt, OrderPriority.DEFAULT);
        store.TryDequeue(out var first);
        Assert.Same(defaultEvt, first);
    }

    [Fact]
    public void TryDequeue_HighBeforeDefaultBeforeLast()
    {
        var store = new DomainEventStore();
        var high = new TestEvent();
        var def = new TestEvent();
        var last = new TestEvent();
        store.EnqueueEvent(last, OrderPriority.LAST);
        store.EnqueueEvent(def, OrderPriority.DEFAULT);
        store.EnqueueEvent(high, OrderPriority.HIGH);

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
        var store = new DomainEventStore();
        var first = new TestEvent();
        var second = new TestEvent();
        store.EnqueueEvent(first);
        store.EnqueueEvent(second);

        store.TryDequeue(out var r1);
        store.TryDequeue(out var r2);

        Assert.Same(first, r1);
        Assert.Same(second, r2);
    }

    // ── IDomainEventStoreConsumer interface ───────────────────────────────

    [Fact]
    public void DomainEventStore_ImplementsConsumerInterface()
    {
        Assert.IsAssignableFrom<IDomainEventStoreConsumer>(new DomainEventStore());
    }
}
