# Comharte.Kernel.Components — Cache

Two caching abstractions wrapping .NET's built-in providers: an in-memory cache for single-instance scenarios and a distributed cache for multi-instance workloads. The distributed cache supports Redis (password-based or Managed Identity) with an automatic fallback to in-process memory when no configuration is present.

## In-memory cache

### Registration

```csharp
builder.Services.AddInMemoryCache();
```

Registers `IInMemoryCache` as a singleton. Internally calls `AddMemoryCache()`.

### Interface

```csharp
public interface IInMemoryCache
{
    TValue? Get<TValue>(string key);
    bool TryGet<TValue>(string key, out TValue? value);
    void Set<TValue>(string key, TValue value, TimeSpan? absoluteExpiration = null);
    TValue GetOrCreate<TValue>(string key, Func<TValue> factory, TimeSpan? absoluteExpiration = null);
    void Remove(string key);
}
```

All operations are synchronous. Objects are stored by reference — no serialisation.

---

## Distributed cache

### Registration

```csharp
builder.Services.AddDistributedCache(builder.Configuration);
```

Optionally pass an `Action<CacheRegistration.Options>` to configure Managed Identity:

```csharp
builder.Services.AddDistributedCache(builder.Configuration, options =>
{
    options.TokenCredential = new ManagedIdentityCredential();
});
```

#### Provider selection

| Condition | Provider |
|---|---|
| No `Cache` config section | `AddDistributedMemoryCache()` (in-process fallback) |
| `Cache:ConnectionString` present, no `TokenCredential` | `AddStackExchangeRedisCache` with connection string |
| `Cache:ConnectionString` present, `TokenCredential` set | `AddStackExchangeRedisCache` with Managed Identity |

If the `Cache` section is present but `ConnectionString` is empty, `ConfigurationException` is thrown at startup.

### Interface

```csharp
public interface IDistributedCache
{
    Task<TValue?> GetAsync<TValue>(string key, CancellationToken cancellationToken = default);
    Task SetAsync<TValue>(string key, TValue value, TimeSpan? absoluteExpiration = null, CancellationToken cancellationToken = default);
    Task<TValue> GetOrCreateAsync<TValue>(string key, Func<Task<TValue>> factory, TimeSpan? absoluteExpiration = null, CancellationToken cancellationToken = default);
    Task RemoveAsync(string key, CancellationToken cancellationToken = default);
}
```

Values are JSON-serialised to `byte[]` using `System.Text.Json` before storage.

### Configuration

```json
{
  "Cache": {
    "ConnectionString": "myredis.redis.cache.windows.net:6380"
  }
}
```

| Field | Type | Description |
|---|---|---|
| `ConnectionString` | `string` | Redis connection string or endpoint. For Managed Identity use the bare endpoint (e.g. `myredis.redis.cache.windows.net:6380`); for password auth include credentials in the string. |

### Managed Identity

Azure Cache for Redis supports Microsoft Entra ID (Managed Identity) authentication. Provide the Redis endpoint as `ConnectionString` and supply a `TokenCredential` via options:

```csharp
// System-assigned Managed Identity
builder.Services.AddDistributedCache(builder.Configuration, options =>
    options.TokenCredential = new ManagedIdentityCredential());

// User-assigned Managed Identity
builder.Services.AddDistributedCache(builder.Configuration, options =>
    options.TokenCredential = new ManagedIdentityCredential("client-id"));

// From the Azure Identity component
builder.Services.AddDistributedCache(builder.Configuration, options =>
    options.TokenCredential = azureIdentityProvider.Default.Credentials);
```

When `TokenCredential` is set, the component calls `AzureCacheForRedis.ConfigureForAzureWithTokenCredentialAsync` (from `Microsoft.Azure.StackExchangeRedis`) and sets `Ssl = true` and `AbortOnConnectFail = false` on the connection options. When not set, the connection string is used as-is and the MI step is skipped.

### Service registrations

`AddDistributedCache` registers:

| Service | Implementation |
|---|---|
| `Microsoft.Extensions.Caching.Distributed.IDistributedCache` | Redis or in-memory (backing provider) |
| `IDistributedCache` | `DistributedCache` (our wrapper) |
