namespace Comharte.Kernel.Hosting.WorkerServices;

public interface IWorkerServiceScheduler
{    
    public Task DelayOnSuccess(CancellationToken cancellationToken);

    public Task DelayOnError(Exception ex, CancellationToken cancellationToken);
}