namespace Comharte.Kernel.Components.Azure;

public interface IComponentCachedFactory<TComponent, TComponentKey>
    where TComponentKey : notnull
{
    TComponent Obtain(TComponentKey key);

    IEnumerable<TComponent> Obtain(IEnumerable<TComponentKey> keys);
}

public abstract class ComponentCachedFactory<TComponent, TComponentKey> : IComponentCachedFactory<TComponent, TComponentKey>
    where TComponentKey : notnull
{
    private readonly object _cacheLock = new();

    private readonly Dictionary<TComponentKey, TComponent> _cache = [];

    public IEnumerable<TComponent> Obtain(IEnumerable<TComponentKey> keys)
    {
        foreach (var k in keys)
        {
            yield return Obtain(k);
        }
    }

    public TComponent Obtain(TComponentKey key)
    {
        if (_cache.TryGetValue(key, out var component) && IsValid(component))
        {
            return component;
        }

        lock (_cacheLock)
        {
            if (_cache.TryGetValue(key, out component))
            {
                if (IsValid(component))
                {
                    return component;
                }

                _cache.Remove(key);
                Dispose(component);
            }

            component = Create(key);
            _cache[key] = component;
            return component;
        }
    }

    protected abstract bool IsValid(TComponent component);

    protected abstract TComponent Create(TComponentKey key);

    private static void Dispose(TComponent component)
    {
        if (component is IAsyncDisposable asyncDisposable)
        {
            asyncDisposable.DisposeAsync().AsTask().GetAwaiter().GetResult();
        }
        else if (component is IDisposable disposable)
        {
            disposable.Dispose();
        }
    }
}
