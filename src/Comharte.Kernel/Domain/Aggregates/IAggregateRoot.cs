namespace Comharte.Kernel.Domain.Aggregates;

public interface IAggregateRoot : IHasGlobalId, IDomainEventStoreConsumer
{
    void OnCreate(string createdBy, DateTime createdAt);
    void OnModify(string modifiedBy, DateTime modifiedAt);
    void OnDelete(string modifiedBy, DateTime modifiedAt);
}
