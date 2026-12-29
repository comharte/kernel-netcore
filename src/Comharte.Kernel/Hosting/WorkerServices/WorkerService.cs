namespace Comharte.Kernel.Hosting.WorkerServices;

public abstract class WorkerService : BackgroundService
{
    private readonly ILogger<WorkerService> _logger;

    private readonly IApplicationWorker _applicationWorker;

    public WorkerService(IApplicationWorker applicationWorker, ILogger<WorkerService> logger)
    {
        _applicationWorker = applicationWorker;
        _logger = logger;
        ExecuteTaskTimeout = TimeSpan.FromSeconds(55);
    }

    protected TimeSpan? ExecuteTaskTimeout { get; set; }

    protected IApplicationWorker ApplicationWorker => _applicationWorker;

    protected abstract IWorkerServiceScheduler Scheduler { get; }

    protected abstract Task ExecuteTaskAsync(CancellationToken cancellationToken);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (ExecuteTaskTimeout.HasValue)
                {
                    using var cts = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
                    cts.CancelAfter(ExecuteTaskTimeout.Value);
                    await ExecuteTaskAsync(cts.Token).ConfigureAwait(false);
                }
                else
                {
                    await ExecuteTaskAsync(stoppingToken).ConfigureAwait(false);
                }

                await Scheduler.DelayOnSuccess(stoppingToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while executing the worker service task.");
                await Scheduler.DelayOnError(ex, stoppingToken).ConfigureAwait(false);
            }
        }
    }
}