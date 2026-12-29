namespace Comharte.Kernel.Components.Threading.Schedulers;

public interface IScheduler
{
    bool ActiveScheduling { get; }

    Task Delay(CancellationToken cancellationToken);

    Task DelayOnException(Exception exception, CancellationToken cancellationToken);
}
