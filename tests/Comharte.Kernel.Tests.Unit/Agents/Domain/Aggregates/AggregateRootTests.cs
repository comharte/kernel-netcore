namespace Comharte.Kernel.Tests.Unit.Domain.Aggregates;

public class AggregateRootTests
{
    private sealed class TestAggregate : AggregateRoot
    {
        public void Raise(IEvent evt) => RaiseDomainEvent(evt);
    }

    private sealed class OrderPlaced : IEvent { }
    private sealed class OrderShipped : IEvent { }

    // ── IHasGlobalId ──────────────────────────────────────────────────────

    [Fact]
    public void GlobalId_DefaultsToNonEmptyGuid()
    {
        var aggregate = new TestAggregate();
        Assert.NotEqual(Guid.Empty, aggregate.GlobalId);
    }

    [Fact]
    public void GlobalId_IsUnique_AcrossInstances()
    {
        var a = new TestAggregate();
        var b = new TestAggregate();
        Assert.NotEqual(a.GlobalId, b.GlobalId);
    }

    // ── IDomainEventStoreConsumer — empty ─────────────────────────────────

    [Fact]
    public void TryDequeue_NoEvents_ReturnsFalse()
    {
        var aggregate = new TestAggregate();
        Assert.False(aggregate.TryDequeue(out _));
    }

    [Fact]
    public void TryDequeue_NoEvents_OutIsNull()
    {
        var aggregate = new TestAggregate();
        aggregate.TryDequeue(out var result);
        Assert.Null(result);
    }

    // ── RaiseDomainEvent / TryDequeue ────────────────────────────────

    [Fact]
    public void TryDequeue_AfterRaise_ReturnsTrueAndEvent()
    {
        var aggregate = new TestAggregate();
        var evt = new OrderPlaced();
        aggregate.Raise(evt);
        var found = aggregate.TryDequeue(out var result);
        Assert.True(found);
        Assert.Same(evt, result);
    }

    [Fact]
    public void TryDequeue_AfterDequeue_IsEmpty()
    {
        var aggregate = new TestAggregate();
        aggregate.Raise(new OrderPlaced());
        aggregate.TryDequeue(out _);
        Assert.False(aggregate.TryDequeue(out _));
    }

    [Fact]
    public void TryDequeue_PreservesFifoOrder()
    {
        var aggregate = new TestAggregate();
        var first = new OrderPlaced();
        var second = new OrderShipped();
        aggregate.Raise(first);
        aggregate.Raise(second);

        aggregate.TryDequeue(out var r1);
        aggregate.TryDequeue(out var r2);

        Assert.Same(first, r1);
        Assert.Same(second, r2);
    }

    // ── Interface contracts ───────────────────────────────────────────────

    [Fact]
    public void AggregateRoot_ImplementsIAggregateRoot()
    {
        Assert.IsAssignableFrom<IAggregateRoot>(new TestAggregate());
    }

    [Fact]
    public void AggregateRoot_ImplementsIHasGlobalId()
    {
        Assert.IsAssignableFrom<IHasGlobalId>(new TestAggregate());
    }

    [Fact]
    public void AggregateRoot_ImplementsIDomainEventStoreConsumer()
    {
        Assert.IsAssignableFrom<IDomainEventStoreConsumer>(new TestAggregate());
    }

    // ── Lifecycle — virtual no-ops by default ─────────────────────────────

    [Fact]
    public void OnCreate_DoesNotThrowByDefault()
    {
        var ex = Record.Exception(() => new TestAggregate().OnCreate("alice", DateTime.UtcNow));
        Assert.Null(ex);
    }

    [Fact]
    public void OnModify_DoesNotThrowByDefault()
    {
        var ex = Record.Exception(() => new TestAggregate().OnModify("alice", DateTime.UtcNow));
        Assert.Null(ex);
    }

    [Fact]
    public void OnDelete_DoesNotThrowByDefault()
    {
        var ex = Record.Exception(() => new TestAggregate().OnDelete("alice", DateTime.UtcNow));
        Assert.Null(ex);
    }

    [Fact]
    public void OnCreate_CanBeOverridden()
    {
        var called = false;
        var aggregate = new OverridingAggregate(onCreate: () => called = true);
        aggregate.OnCreate("alice", DateTime.UtcNow);
        Assert.True(called);
    }

    private sealed class OverridingAggregate : AggregateRoot
    {
        private readonly Action _onCreate;
        public OverridingAggregate(Action onCreate) => _onCreate = onCreate;
        public override void OnCreate(string createdBy, DateTime createdAt) => _onCreate();
    }
}
