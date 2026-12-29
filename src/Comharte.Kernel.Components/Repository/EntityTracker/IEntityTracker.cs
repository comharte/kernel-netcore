namespace Comharte.Kernel.Components.Repository.EntityTracker;

public interface IEntityTracker
{
    public void TrackEntity(object entity);

    public IEnumerable<object> GetCreatedEntities();

    public IEnumerable<object> GetModifiedEntities();

    public IEnumerable<object> GetDeletedEntities();

    public IEnumerable<T> GetTrackedEntities<T>()
        where T : class;
}
