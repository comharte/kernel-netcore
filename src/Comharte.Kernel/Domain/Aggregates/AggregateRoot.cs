namespace Comharte.Kernel.Domain.Aggregates;

public abstract class AggregateRoot : IAggregateRoot
{
    protected readonly DomainEventStore DomainEvents = new();

    public Guid GlobalId { get; protected set; } = Guid.NewGuid();

    protected void RaiseDomainEvent(IEvent domainEvent)
    {
        DomainEvents.EnqueueEvent(domainEvent);
    }

    public bool TryDequeue([MaybeNullWhen(false)] out object eventData)
    {
        return DomainEvents.TryDequeue(out eventData);
    }

    public virtual void OnCreate(string createdBy, DateTime createdAt) { }
    public virtual void OnModify(string modifiedBy, DateTime modifiedAt) { }
    public virtual void OnDelete(string modifiedBy, DateTime modifiedAt) { }
}
