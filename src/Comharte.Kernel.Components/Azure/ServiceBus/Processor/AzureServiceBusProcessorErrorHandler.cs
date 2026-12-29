namespace Comharte.Kernel.Components.Azure.ServiceBus.Processor;

internal class AzureServiceBusProcessorErrorHandler : IAzureServiceBusProcessorErrorHandler
{
    private sealed class SuspensionTask
    {
        private const string SuspensionTaskKeyPrefix = "AzureServiceBusProcessorErrorHandler_Suspend";

        private readonly AzureServiceBusProcessor _processor;

        private readonly TimeSpan _suspensionTime;

        private readonly ILogger _logger;

        public SuspensionTask(AzureServiceBusProcessor processor, TimeSpan suspensionTime, ILogger logger)
        {
            _processor = processor;
            _suspensionTime = suspensionTime;
            _logger = logger;
        }

        public string Key => $"{SuspensionTaskKeyPrefix}:{_processor.GetHashCode()}";

        public async Task Suspend(CancellationToken cancellation)
        {
            _logger.LogWarning("{Processor} processor: suspending processing for {SuspensionTime} seconds.", _processor.Identifier, _suspensionTime.TotalSeconds);
            await _processor.StopProcessingAsync(cancellation);

            _logger.LogWarning("{Processor} processor: suspended.", _processor.Identifier);
            await Task.Delay(_suspensionTime, cancellation);

            _logger.LogWarning("{Processor} processor: resuming processing.", _processor.Identifier);
            await _processor.StartProcessingAsync(cancellation);

            _logger.LogWarning("{Processor} processor: resumed.", _processor.Identifier);
        }
    }

    private static readonly ServiceBusFailureReason[] CriticalFailureReasons =
    [
        ServiceBusFailureReason.MessagingEntityNotFound,
        ServiceBusFailureReason.MessagingEntityDisabled,
        ServiceBusFailureReason.ServiceCommunicationProblem
    ];

    private readonly ILogger<AzureServiceBusProcessorErrorHandler> _logger;

    private readonly Dictionary<string, Task> _suspensionTasks = [];

    private readonly object _suspensionLock = new();

    public AzureServiceBusProcessorErrorHandler(ILogger<AzureServiceBusProcessorErrorHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(AzureServiceBusProcessor processor, ProcessErrorEventArgs error)
    {
        if (IsExceptionCritical(error.Exception))
        {
            _logger.LogCritical(error.Exception, "Azure Service Bus Processor critical exception");
            SuspendProcessor(processor);
        }
        else
        {
            _logger.LogError(error.Exception, "Azure Service Bus Processor exception");
        }

        return Task.CompletedTask;
    }

    private void SuspendProcessor(AzureServiceBusProcessor processor)
    {
        var suspensionTask = new SuspensionTask(processor, TimeSpan.FromMinutes(3), _logger);

        lock (_suspensionLock)
        {
            if (_suspensionTasks.ContainsKey(suspensionTask.Key))
            {
                return;
            }

            var task = Task.Run(() => suspensionTask.Suspend(CancellationToken.None));
            task.ContinueWith(_ =>
            {
                lock (_suspensionLock)
                {
                    _suspensionTasks.Remove(suspensionTask.Key);
                }
            });
            _suspensionTasks[suspensionTask.Key] = task;
        }
    }

    public static bool IsExceptionCritical(Exception ex)
        => ex is TimeoutException
            || ex is WebSocketException
            || ex is UnauthorizedAccessException
            || (ex is ServiceBusException sbe && CriticalFailureReasons.Contains(sbe.Reason));
}
