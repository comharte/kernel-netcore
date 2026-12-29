namespace Comharte.Kernel.Application.Services;

public interface IEntityTracker
{
    public void TrackEntity(object entity);

    IEnumerable<object> GetCreatedEntities();

    IEnumerable<object> GetModifiedEntities();

    IEnumerable<object> GetDeletedEntities();

    IEnumerable<T> GetTrackedEntities<T>()
        where T : class;
}
