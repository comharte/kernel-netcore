using Comharte.Kernel.Components.Cache;

namespace Comharte.Kernel.Tests.Unit.Application.Orchestrators;

public class IdempotencyOrchestratorTests
{
    private const string RequestId = "req-123";

    // ── GetPreviousExecutionResultAsync ───────────────────────────────────

    [Fact]
    public async Task GetPreviousExecutionResultAsync_CacheMiss_ReturnsNull()
    {
        var cache = new StubCache();
        var orchestrator = Make(cache);

        var result = await orchestrator.GetPreviousExecutionResultAsync<string>(CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetPreviousExecutionResultAsync_CacheHit_ReturnsCachedValue()
    {
        var cache = new StubCache();
        var orchestrator = Make(cache);
        await orchestrator.SetExecutionResultAsync("cached", CancellationToken.None);

        var result = await orchestrator.GetPreviousExecutionResultAsync<string>(CancellationToken.None);

        Assert.Equal("cached", result);
    }

    // ── SetExecutionResultAsync ───────────────────────────────────────────

    [Fact]
    public async Task SetExecutionResultAsync_StoresWithRequestIdInKey()
    {
        var cache = new StubCache();
        var orchestrator = Make(cache);

        await orchestrator.SetExecutionResultAsync("value", CancellationToken.None);

        Assert.Contains(RequestId, cache.LastKey);
    }

    [Fact]
    public async Task SetExecutionResultAsync_UsesDurationFromOptions()
    {
        var cache = new StubCache();
        var options = new IdempotencyOptions(o => o.SetDefaultCacheDuration(TimeSpan.FromHours(2)));
        var orchestrator = Make(cache, options);

        await orchestrator.SetExecutionResultAsync("value", CancellationToken.None);

        Assert.Equal(TimeSpan.FromHours(2), cache.LastExpiration);
    }

    [Fact]
    public async Task SetExecutionResultAsync_UsesPerTypeDuration()
    {
        var cache = new StubCache();
        var options = new IdempotencyOptions(o => o.SetCacheDuration<string>(TimeSpan.FromMinutes(5)));
        var orchestrator = Make(cache, options);

        await orchestrator.SetExecutionResultAsync("value", CancellationToken.None);

        Assert.Equal(TimeSpan.FromMinutes(5), cache.LastExpiration);
    }

    // ── GetPreviousExecutionResultAsync uses same key as Set ─────────────

    [Fact]
    public async Task GetAndSet_UseSameKey()
    {
        var cache = new StubCache();
        var orchestrator = Make(cache);

        await orchestrator.SetExecutionResultAsync(42, CancellationToken.None);
        var setKey = cache.LastKey;

        await orchestrator.GetPreviousExecutionResultAsync<int>(CancellationToken.None);
        var getKey = cache.LastKey;

        Assert.Equal(setKey, getKey);
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    private static IdempotencyOrchestrator Make(StubCache cache, IdempotencyOptions? options = null)
        => new(cache, new StubExecutionMetadataProvider(RequestId), options ?? new IdempotencyOptions(_ => { }));

    private sealed class StubCache : IDistributedCache
    {
        private readonly Dictionary<string, object?> _store = [];

        public string LastKey { get; private set; } = string.Empty;
        public TimeSpan? LastExpiration { get; private set; }

        public Task<TValue?> GetAsync<TValue>(string key, CancellationToken cancellationToken = default)
        {
            LastKey = key;
            if (_store.TryGetValue(key, out var value))
                return Task.FromResult((TValue?)value);
            return Task.FromResult(default(TValue));
        }

        public Task SetAsync<TValue>(string key, TValue value, TimeSpan? absoluteExpiration = null, CancellationToken cancellationToken = default)
        {
            LastKey = key;
            LastExpiration = absoluteExpiration;
            _store[key] = value;
            return Task.CompletedTask;
        }

        public Task<TValue> GetOrCreateAsync<TValue>(string key, Func<Task<TValue>> factory, TimeSpan? absoluteExpiration = null, CancellationToken cancellationToken = default)
            => throw new NotImplementedException();

        public Task RemoveAsync(string key, CancellationToken cancellationToken = default)
            => throw new NotImplementedException();
    }

    private sealed class StubExecutionMetadataProvider(string requestId) : IExecutionMetadataProvider
    {
        private readonly StubExecutionMetadata _metadata = new(requestId);

        public IExecutionMetadata Initialize(ExecutionMetadataInitializationRequest request) => _metadata;
        public IExecutionMetadata GetCurrent() => _metadata;
        public void ThrowIfNotInitialized() { }

        private sealed class StubExecutionMetadata(string requestId) : IExecutionMetadata
        {
            public string RequestId => requestId;
            public string CorrelationId => string.Empty;
            public string CausationId => string.Empty;
            public string Protocol => string.Empty;
            public string RequestType => string.Empty;

            private readonly Dictionary<string, StringValues> _empty = [];
            public StringValues this[string key] => _empty[key];
            public IEnumerable<string> Keys => _empty.Keys;
            public IEnumerable<StringValues> Values => _empty.Values;
            public int Count => _empty.Count;
            public bool ContainsKey(string key) => _empty.ContainsKey(key);
            public bool TryGetValue(string key, [System.Diagnostics.CodeAnalysis.MaybeNullWhen(false)] out StringValues value) => _empty.TryGetValue(key, out value);
            public IEnumerator<KeyValuePair<string, StringValues>> GetEnumerator() => _empty.GetEnumerator();
            IEnumerator IEnumerable.GetEnumerator() => _empty.GetEnumerator();
        }
    }
}
