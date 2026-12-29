namespace Comharte.Kernel.Components.Time;

public static class TimeProviderExtensions
{
    public static DateTime SystemDate(this TimeProvider timeProvider)
        => timeProvider.GetUtcNow().UtcDateTime;

    public static DateTimeOffset SystemDateOffset(this TimeProvider timeProvider)
        => timeProvider.GetUtcNow();
}
