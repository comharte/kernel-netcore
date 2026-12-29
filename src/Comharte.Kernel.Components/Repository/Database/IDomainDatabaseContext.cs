namespace Comharte.Kernel.Components.Repository.Database;

internal interface IDomainDatabaseContext
{
    IQueryable<T> Select<T>(string? selector, bool trackEntities)
        where T : class;

    IQueryable<T> Sort<T>(IQueryable<T> query, Queue<string> sorts)
        where T : class;

    IEnumerable<object> GetTrackedEntitiesByState(EntityState? state = null);

    void AttachEntity(object entity);
}
