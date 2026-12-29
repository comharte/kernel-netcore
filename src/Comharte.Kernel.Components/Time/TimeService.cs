namespace Comharte.Kernel.Components.Time;

internal class TimeService : ITimeService
{
    private readonly TimeProvider _timeProvider;

    public TimeService(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
    }

    public DateTime SystemDate()
        => _timeProvider.SystemDate();

    public DateTimeOffset SystemDateOffset()
        => _timeProvider.SystemDateOffset();
}
