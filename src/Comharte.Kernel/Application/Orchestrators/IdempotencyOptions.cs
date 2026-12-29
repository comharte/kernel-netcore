namespace Comharte.Kernel.Application.Orchestrators;

public class IdempotencyOptions : LockedOptions
{
    private readonly Dictionary<string, TimeSpan> _cacheDurations = [];

    public IdempotencyOptions(Action<IdempotencyOptions>? configure)
    {
        configure?.Invoke(this);
        Lock();
    }

    public TimeSpan DefaultCacheDuration { get; private set; } = TimeSpan.FromMinutes(60);

    public void SetDefaultCacheDuration(TimeSpan duration)
        => ThrowIfLocked(() => DefaultCacheDuration = duration);

    public void SetCacheDuration<TResponse>(TimeSpan duration)
        => ThrowIfLocked(() => _cacheDurations[typeof(TResponse).FullName ?? throw new InternalServiceException("Type must have a full name.")] = duration);

    public TimeSpan GetCacheDuration<TResponse>()
        => _cacheDurations.TryGetValue(typeof(TResponse).FullName ?? throw new InternalServiceException("Type must have a full name."), out var duration)
            ? duration
            : DefaultCacheDuration;
}