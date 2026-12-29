namespace Comharte.Kernel.Application.Orchestrators;

internal interface IIdempotencyOrchestrator
{
    public Task<TResult?> GetPreviousExecutionResultAsync<TResult>(CancellationToken cancellationToken);

    public Task SetExecutionResultAsync<TResult>(TResult value, CancellationToken cancellationToken);
}

internal sealed class IdempotencyOrchestrator : IIdempotencyOrchestrator
{
    private const string CACHE_KEY_PREFIX = "IdempotencyOrchestration:";

    private readonly IdempotencyOptions _options;

    private readonly IDistributedCache _cache;

    private readonly IExecutionMetadataProvider _executionMetadataProvider;

    public IdempotencyOrchestrator(IDistributedCache cache, IExecutionMetadataProvider executionMetadataProvider, IdempotencyOptions options)
    {
        _cache = cache;
        _executionMetadataProvider = executionMetadataProvider;
        _options = options;
    }

    private string GetCacheKey()
        => $"{CACHE_KEY_PREFIX}{_executionMetadataProvider.GetCurrent().RequestId}";

    public async Task<TResult?> GetPreviousExecutionResultAsync<TResult>(CancellationToken cancellationToken)
        => await _cache.GetAsync<TResult>(GetCacheKey(), cancellationToken);

    public async Task SetExecutionResultAsync<TResult>(TResult value, CancellationToken cancellationToken)
        => await _cache.SetAsync(GetCacheKey(), value, _options.GetCacheDuration<TResult>(), cancellationToken);
}