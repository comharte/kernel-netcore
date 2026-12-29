using Comharte.Kernel.Components.EventStore;
using System.Diagnostics.CodeAnalysis;

namespace Comharte.Kernel.Components.Tests.Unit.Agents.Repository;

internal class TestEventStoreEntity : IEventStoreConsumer
{
    public int Id { get; set; }
    private readonly Queue<object> _events = new();

    public void Enqueue(object @event) => _events.Enqueue(@event);

    public bool TryDequeue([MaybeNullWhen(false)] out object eventData)
        => _events.TryDequeue(out eventData);
}

internal class TestEventStoreEntityConfiguration : IEntityTypeConfiguration<TestEventStoreEntity>
{
    public void Configure(EntityTypeBuilder<TestEventStoreEntity> builder)
    {
        builder.HasKey(e => e.Id);
    }
}
