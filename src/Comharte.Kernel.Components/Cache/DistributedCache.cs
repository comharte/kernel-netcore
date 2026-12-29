namespace Comharte.Kernel.Components.Cache;

internal class DistributedCache : IDistributedCache
{
    private readonly MsIDistributedCache _cache;

    public DistributedCache(MsIDistributedCache cache)
    {
        _cache = cache;
    }

    public async Task<TValue?> GetAsync<TValue>(string key, CancellationToken cancellationToken = default)
    {
        var bytes = await _cache.GetAsync(key, cancellationToken);

        if (bytes is null)
        {
            return default;
        }

        return JsonSerializer.Deserialize<TValue>(bytes);
    }

    public async Task SetAsync<TValue>(string key, TValue value, TimeSpan? absoluteExpiration = null, CancellationToken cancellationToken = default)
    {
        var options = new DistributedCacheEntryOptions();

        if (absoluteExpiration.HasValue)
        {
            options.AbsoluteExpirationRelativeToNow = absoluteExpiration;
        }

        var bytes = JsonSerializer.SerializeToUtf8Bytes(value);
        await _cache.SetAsync(key, bytes, options, cancellationToken);
    }

    public async Task<TValue> GetOrCreateAsync<TValue>(string key, Func<Task<TValue>> factory, TimeSpan? absoluteExpiration = null, CancellationToken cancellationToken = default)
    {
        var existing = await GetAsync<TValue>(key, cancellationToken);

        if (existing is not null)
        {
            return existing;
        }

        var value = await factory();
        await SetAsync(key, value, absoluteExpiration, cancellationToken);
        return value;
    }

    public Task RemoveAsync(string key, CancellationToken cancellationToken = default)
        => _cache.RemoveAsync(key, cancellationToken);
}
