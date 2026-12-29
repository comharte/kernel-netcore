namespace Comharte.Kernel.Hosting.Messaging.AzureServiceBus;

internal class AzureServiceBusProcessorMessageHandler : IAzureServiceBusProcessorMessageHandler
{
    private readonly IApplicationWorker _applicationWorker;

    public AzureServiceBusProcessorMessageHandler(IApplicationWorker applicationWorker)
    {
        _applicationWorker = applicationWorker;
    }

    public async Task Handle(ProcessMessageEventArgs args, CancellationToken executionCancellation)
        => await _applicationWorker.ProcessAsync(args.Message.Subject, args.Message.Body, new ApplicationWorkerContext
        {
            Protocol = "amqp-asb",
            IsExecutionRequired = false,
            RequestType = args.Message.Subject,
            RequestId = args.Message.MessageId,
            CorrelationId = args.Message.CorrelationId,
            CausationId = args.Message.ApplicationProperties.TryGetValue(nameof(ApplicationWorkerContext.CausationId), out var causationId) ? causationId?.ToString() : null,
            SuppressTransaction = false,
            UseSystemIdentity = true
        }, executionCancellation);
}