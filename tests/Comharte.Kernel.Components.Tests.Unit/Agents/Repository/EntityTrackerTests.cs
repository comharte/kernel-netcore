namespace Comharte.Kernel.Components.Tests.Unit.Agents.Repository;

public class EntityTrackerTests
{
    [Fact]
    public void GetCreatedEntities_ReturnsAddedEntities()
    {
        var (context, accessor) = TestContextFactory.CreateWithAccessor();
        var tracker = new EntityTracker(accessor);

        context.Set<TestEntity>().Add(new TestEntity { Id = 1, Name = "Alpha", Value = 1 });

        var created = tracker.GetCreatedEntities().ToList();

        Assert.Single(created);
        Assert.IsType<TestEntity>(created[0]);
    }

    [Fact]
    public async Task GetModifiedEntities_ReturnsModifiedEntities()
    {
        var (context, accessor) = TestContextFactory.CreateWithAccessor();
        var tracker = new EntityTracker(accessor);

        var entity = new TestEntity { Id = 1, Name = "Alpha", Value = 1 };
        context.Set<TestEntity>().Add(entity);
        await context.SaveChangesAsync();

        entity.Name = "Modified";

        var modified = tracker.GetModifiedEntities().ToList();

        Assert.Single(modified);
        Assert.IsType<TestEntity>(modified[0]);
    }

    [Fact]
    public async Task GetDeletedEntities_ReturnsDeletedEntities()
    {
        var (context, accessor) = TestContextFactory.CreateWithAccessor();
        var tracker = new EntityTracker(accessor);

        var entity = new TestEntity { Id = 1, Name = "Alpha", Value = 1 };
        context.Set<TestEntity>().Add(entity);
        await context.SaveChangesAsync();

        context.Set<TestEntity>().Remove(entity);

        var deleted = tracker.GetDeletedEntities().ToList();

        Assert.Single(deleted);
        Assert.IsType<TestEntity>(deleted[0]);
    }

    [Fact]
    public void GetTrackedEntities_ReturnsOnlySpecifiedType()
    {
        var (context, accessor) = TestContextFactory.CreateWithAccessor();
        var tracker = new EntityTracker(accessor);

        context.Set<TestEntity>().AddRange(
            new TestEntity { Id = 1, Name = "Alpha", Value = 1 },
            new TestEntity { Id = 2, Name = "Beta", Value = 2 });

        var entities = tracker.GetTrackedEntities<TestEntity>().ToList();

        Assert.Equal(2, entities.Count);
        Assert.All(entities, e => Assert.IsType<TestEntity>(e));
    }

    [Fact]
    public void GetCreatedEntities_ReturnsEmpty_WhenNothingTracked()
    {
        var (context, accessor) = TestContextFactory.CreateWithAccessor();
        var tracker = new EntityTracker(accessor);

        var created = tracker.GetCreatedEntities().ToList();

        Assert.Empty(created);
    }

    [Fact]
    public async Task GetTrackedEntities_ReturnsUnchangedEntities()
    {
        var (context, accessor) = TestContextFactory.CreateWithAccessor();
        var tracker = new EntityTracker(accessor);

        var entity = new TestEntity { Id = 1, Name = "Alpha", Value = 1 };
        context.Set<TestEntity>().Add(entity);
        await context.SaveChangesAsync();

        var tracked = tracker.GetTrackedEntities<TestEntity>().ToList();

        Assert.Single(tracked);
        Assert.Same(entity, tracked[0]);
    }

    [Fact]
    public async Task GetTrackedEntities_ByInterface_ReturnsUnchangedEntityImplementingThatInterface()
    {
        var (context, accessor) = TestContextFactory.CreateWithAccessor();
        var tracker = new EntityTracker(accessor);

        var entity = new TestEventStoreEntity { Id = 1 };
        context.Set<TestEventStoreEntity>().Add(entity);
        await context.SaveChangesAsync();

        // entity is now Unchanged — simulates an AggregateRoot that raised events without property changes
        var consumers = tracker.GetTrackedEntities<Comharte.Kernel.Components.EventStore.IEventStoreConsumer>().ToList();

        Assert.Single(consumers);
        Assert.Same(entity, consumers[0]);
    }

    [Fact]
    public void TrackEntity_AttachesEntityToContext()
    {
        var (context, accessor) = TestContextFactory.CreateWithAccessor();
        var tracker = new EntityTracker(accessor);

        var entity = new TestEntity { Id = 42, Name = "Attached", Value = 0 };
        tracker.TrackEntity(entity);

        var tracked = tracker.GetTrackedEntities<TestEntity>().ToList();

        Assert.Single(tracked);
        Assert.Same(entity, tracked[0]);
    }
}
