namespace Comharte.Kernel.Components.Azure.ServiceBus.Processor;

internal class AzureServiceBusProcessorFactory : ComponentCachedFactory<AzureServiceBusProcessor, string>
{
    private readonly AzureServiceBusConfiguration _configuration;

    private readonly IComponentCachedFactory<AzureServiceBusClient, string> _clientFactory;

    private readonly IAzureServiceBusProcessorMessageHandler _messageHandler;

    private readonly IAzureServiceBusProcessorErrorHandler _errorHandler;

    private readonly ILogger<AzureServiceBusProcessor> _logger;

    public AzureServiceBusProcessorFactory(AzureServiceBusConfiguration configuration,
        IComponentCachedFactory<AzureServiceBusClient, string> clientFactory,
        IAzureServiceBusProcessorMessageHandler messageHandler,
        IAzureServiceBusProcessorErrorHandler errorHandler,
        ILogger<AzureServiceBusProcessor> logger)
    {
        _configuration = configuration;
        _clientFactory = clientFactory;
        _messageHandler = messageHandler;
        _errorHandler = errorHandler;
        _logger = logger;
    }

    protected override AzureServiceBusProcessor Create(string key)
    {
        var processorEntity = _configuration.GetProcessorEntity(key);
        var client = _clientFactory.Obtain(processorEntity.HostName);

        var processor = string.IsNullOrEmpty(processorEntity.SubscriptionName)
            ? client.CreateProcessor(processorEntity.EntityPath, new ServiceBusProcessorOptions())
            : client.CreateProcessor(processorEntity.EntityPath, processorEntity.SubscriptionName, new ServiceBusProcessorOptions());

        return new AzureServiceBusProcessor(processor, _messageHandler, _errorHandler, _logger);
    }

    protected override bool IsValid(AzureServiceBusProcessor component)
        => !component.IsClosed;
}
