namespace Comharte.Kernel.Components.Cache;

public interface IDistributedCache
{
    Task<TValue?> GetAsync<TValue>(string key, CancellationToken cancellationToken = default);

    Task SetAsync<TValue>(string key, TValue value, TimeSpan? absoluteExpiration = null, CancellationToken cancellationToken = default);

    Task<TValue> GetOrCreateAsync<TValue>(string key, Func<Task<TValue>> factory, TimeSpan? absoluteExpiration = null, CancellationToken cancellationToken = default);

    Task RemoveAsync(string key, CancellationToken cancellationToken = default);
}
