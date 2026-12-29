namespace Comharte.Kernel.Components.Cache;

public interface IInMemoryCache
{
    TValue? Get<TValue>(string key);

    bool TryGet<TValue>(string key, out TValue? value);

    void Set<TValue>(string key, TValue value, TimeSpan? absoluteExpiration = null);

    TValue GetOrCreate<TValue>(string key, Func<TValue> factory, TimeSpan? absoluteExpiration = null);

    void Remove(string key);
}
