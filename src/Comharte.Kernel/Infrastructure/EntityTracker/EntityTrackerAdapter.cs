using KernelTracker = Comharte.Kernel.Application.Services.IEntityTracker;
using ComponentsTracker = Comharte.Kernel.Components.Repository.EntityTracker.IEntityTracker;

namespace Comharte.Kernel.Infrastructure.EntityTracker;

internal sealed class EntityTrackerAdapter : KernelTracker
{
    private readonly ComponentsTracker _inner;

    public EntityTrackerAdapter(ComponentsTracker inner)
    {
        _inner = inner;
    }

    public void TrackEntity(object entity)
        => _inner.TrackEntity(entity);

    public IEnumerable<object> GetCreatedEntities()
        => _inner.GetCreatedEntities();

    public IEnumerable<object> GetModifiedEntities()
        => _inner.GetModifiedEntities();

    public IEnumerable<object> GetDeletedEntities()
        => _inner.GetDeletedEntities();

    public IEnumerable<T> GetTrackedEntities<T>()
        where T : class
        => _inner.GetTrackedEntities<T>();
}
