namespace Comharte.Kernel.Components.Azure.ServiceBus.Processor;

internal class AzureServiceBusProcessor
{
    private readonly ServiceBusProcessor _processor;
    private readonly ILogger<AzureServiceBusProcessor> _logger;

    public AzureServiceBusProcessor(ServiceBusProcessor processor,
        IAzureServiceBusProcessorMessageHandler messageHandler,
        IAzureServiceBusProcessorErrorHandler errorHandler,
        ILogger<AzureServiceBusProcessor> logger)
    {
        _processor = processor;
        _logger = logger;
        _processor.ProcessMessageAsync += args => HandleMessage(args, messageHandler);
        _processor.ProcessErrorAsync += args => errorHandler.Handle(this, args);
    }

    private async Task HandleMessage(ProcessMessageEventArgs args, IAzureServiceBusProcessorMessageHandler messageHandler)
    {
        _logger.LogInformation("Received message {MessageId} with correlation {CorrelationId} and subject '{Subject}'.",
            args.Message.MessageId, args.Message.CorrelationId, args.Message.Subject);

        var lockRemaining = args.Message.LockedUntil - DateTimeOffset.UtcNow;
        var maxRenewal = _processor.MaxAutoLockRenewalDuration;
        var timeout = (maxRenewal > TimeSpan.Zero
            ? TimeSpan.FromTicks(Math.Min(lockRemaining.Ticks, maxRenewal.Ticks))
            : lockRemaining) - TimeSpan.FromSeconds(1);

        using var cts = CancellationTokenSource.CreateLinkedTokenSource(args.CancellationToken);
        cts.CancelAfter(timeout);

        await messageHandler.Handle(args, cts.Token);
    }

    public bool IsClosed => _processor.IsClosed;

    public string Identifier => _processor.Identifier;

    public Task StartProcessingAsync(CancellationToken cancellation)
        => _processor.StartProcessingAsync(cancellation);

    public Task StopProcessingAsync(CancellationToken cancellation)
        => _processor.StopProcessingAsync(cancellation);
}
