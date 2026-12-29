namespace Comharte.Kernel.Components.Time;

public interface ITimeService
{
    DateTime SystemDate();

    DateTimeOffset SystemDateOffset();
}
