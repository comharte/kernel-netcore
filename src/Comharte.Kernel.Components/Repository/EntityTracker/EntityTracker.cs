namespace Comharte.Kernel.Components.Repository.EntityTracker;

internal class EntityTracker : IEntityTracker
{
    private readonly IDomainDatabaseContextAccessor _databaseAccessor;

    public EntityTracker(IDomainDatabaseContextAccessor databaseAccessor)
    {
        _databaseAccessor = databaseAccessor;
    }

    public IEnumerable<object> GetCreatedEntities()
        => _databaseAccessor.Context.GetTrackedEntitiesByState(EntityState.Added);

    public IEnumerable<object> GetDeletedEntities()
        => _databaseAccessor.Context.GetTrackedEntitiesByState(EntityState.Deleted);

    public IEnumerable<object> GetModifiedEntities()
        => _databaseAccessor.Context.GetTrackedEntitiesByState(EntityState.Modified);

    public void TrackEntity(object entity)
        => _databaseAccessor.Context.AttachEntity(entity);

    public IEnumerable<T> GetTrackedEntities<T>()
        where T : class
        => _databaseAccessor.Context.GetTrackedEntitiesByState().OfType<T>();
}
