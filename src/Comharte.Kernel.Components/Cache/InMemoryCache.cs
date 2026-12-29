namespace Comharte.Kernel.Components.Cache;

internal class InMemoryCache : IInMemoryCache
{
    private readonly IMemoryCache _cache;

    public InMemoryCache(IMemoryCache cache)
    {
        _cache = cache;
    }

    public TValue? Get<TValue>(string key)
        => _cache.TryGetValue<TValue>(key, out var value) ? value : default;

    public bool TryGet<TValue>(string key, out TValue? value)
        => _cache.TryGetValue(key, out value);

    public void Set<TValue>(string key, TValue value, TimeSpan? absoluteExpiration = null)
    {
        var options = new MemoryCacheEntryOptions();

        if (absoluteExpiration.HasValue)
        {
            options.AbsoluteExpirationRelativeToNow = absoluteExpiration;
        }

        _cache.Set(key, value, options);
    }

    public TValue GetOrCreate<TValue>(string key, Func<TValue> factory, TimeSpan? absoluteExpiration = null)
    {
        if (_cache.TryGetValue<TValue>(key, out var cached))
        {
            return cached!;
        }

        var value = factory();
        Set(key, value, absoluteExpiration);
        return value;
    }

    public void Remove(string key)
        => _cache.Remove(key);
}
