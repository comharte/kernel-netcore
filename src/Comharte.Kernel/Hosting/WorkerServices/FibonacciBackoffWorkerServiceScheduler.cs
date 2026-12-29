namespace Comharte.Kernel.Hosting.WorkerServices;

public class FibonacciBackoffWorkerServiceScheduler : IWorkerServiceScheduler
{
    private static readonly TimeSpan MinimumDelay = TimeSpan.FromSeconds(1);

    private readonly TimeSpan _successDelay;
    private readonly TimeSpan _baseErrorDelay;
    private readonly TimeSpan _maxErrorDelay;

    private int _fibA = 0;
    private int _fibB = 1;

    public FibonacciBackoffWorkerServiceScheduler(TimeSpan successDelay)
        : this(successDelay, successDelay, TimeSpan.FromHours(1))
    { }

    public FibonacciBackoffWorkerServiceScheduler(
        TimeSpan successDelay,
        TimeSpan baseErrorDelay,
        TimeSpan maxErrorDelay)
    {
        if (successDelay < MinimumDelay)
            throw new ArgumentOutOfRangeException(nameof(successDelay), $"Must be at least {MinimumDelay.TotalSeconds}s.");
        if (baseErrorDelay < MinimumDelay)
            throw new ArgumentOutOfRangeException(nameof(baseErrorDelay), $"Must be at least {MinimumDelay.TotalSeconds}s.");
        if (maxErrorDelay < baseErrorDelay)
            throw new ArgumentOutOfRangeException(nameof(maxErrorDelay), "Must be greater than or equal to baseErrorDelay.");

        _successDelay = successDelay;
        _baseErrorDelay = baseErrorDelay;
        _maxErrorDelay = maxErrorDelay;
    }

    public Task DelayOnSuccess(CancellationToken cancellationToken)
    {
        _fibA = 0;
        _fibB = 1;
        return Task.Delay(_successDelay, cancellationToken);
    }

    public Task DelayOnError(Exception ex, CancellationToken cancellationToken)
    {
        var delay = TimeSpan.FromTicks(Math.Min(
            (_baseErrorDelay * _fibB).Ticks,
            _maxErrorDelay.Ticks));

        (_fibA, _fibB) = (_fibB, _fibA + _fibB);

        return Task.Delay(delay, cancellationToken);
    }
}
