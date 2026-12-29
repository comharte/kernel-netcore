namespace Comharte.Kernel.Components.Azure.ServiceBus;

internal class AzureServiceBusInitializer
{
    private readonly object _initializationLock = new();

    private readonly IComponentCachedFactory<AzureServiceBusClient, string> _clients;

    private readonly IComponentCachedFactory<AzureServiceBusSender, string> _senders;

    private readonly IComponentCachedFactory<AzureServiceBusProcessor, string> _processors;

    private readonly ILogger<AzureServiceBusInitializer> _logger;

    private readonly AzureServiceBusConfiguration _configuration;

    private readonly IServiceInstance _serviceInstance;

    private readonly IAzureIdentity _azureIdentity;

    private bool _initializationStarted;

    public AzureServiceBusInitializer(ILogger<AzureServiceBusInitializer> logger,
        AzureServiceBusConfiguration configuration,
        IComponentCachedFactory<AzureServiceBusClient, string> clients,
        IComponentCachedFactory<AzureServiceBusSender, string> senders,
        IComponentCachedFactory<AzureServiceBusProcessor, string> processors,
        IServiceInstance serviceInstance,
        IAzureIdentity azureIdentity)
    {
        _logger = logger;
        _configuration = configuration;
        _clients = clients;
        _senders = senders;
        _processors = processors;
        _serviceInstance = serviceInstance;
        _azureIdentity = azureIdentity;
        _initializationStarted = false;
    }

    public async Task Initialize(CancellationToken cancellation)
    {
        lock (_initializationLock)
        {
            if (_initializationStarted)
            {
                return;
            }

            _initializationStarted = true;
        }

        _configuration.Resolve(_serviceInstance);

        if (_configuration.EnsureSubscriptionExists)
        {
            await EnsureSubscriptionsExist(cancellation);
        }

        _clients.Obtain(_configuration.GetHosts());
        var senders = _senders.Obtain(_configuration.Senders.Keys);
        var processors = _processors.Obtain(_configuration.Processors.Keys);
        var processorsInitTasks = processors.Select(p => p.StartProcessingAsync(cancellation));

        await Task.WhenAll(processorsInitTasks);

        if (!senders.Any())
        {
            _logger.LogWarning("No Azure Service Bus senders configured.");
        }
        if (!processors.Any())
        {
            _logger.LogWarning("No Azure Service Bus processors configured.");
        }
    }

    private async Task EnsureSubscriptionsExist(CancellationToken cancellation)
    {
        var subscriptionEntities = _configuration.Processors.Values
            .Where(p => !string.IsNullOrEmpty(p.SubscriptionName))
            .ToList();

        if (subscriptionEntities.Count == 0)
        {
            return;
        }

        var hostGroups = subscriptionEntities.GroupBy(e => e.HostName);

        foreach (var group in hostGroups)
        {
            var adminClient = new ServiceBusAdministrationClient(group.Key, _azureIdentity.Credentials);

            foreach (var entity in group)
            {
                try
                {
                    var exists = await adminClient.SubscriptionExistsAsync(entity.EntityPath, entity.SubscriptionName, cancellation);

                    if (!exists)
                    {
                        var isInstanceScoped = entity.SubscriptionName.Contains(_serviceInstance.Id);

                        if (isInstanceScoped)
                        {
                            var options = new CreateSubscriptionOptions(entity.EntityPath, entity.SubscriptionName)
                            {
                                AutoDeleteOnIdle = TimeSpan.FromMinutes(5)
                            };
                            await adminClient.CreateSubscriptionAsync(options, cancellation);
                        }
                        else
                        {
                            await adminClient.CreateSubscriptionAsync(entity.EntityPath, entity.SubscriptionName, cancellation);
                        }

                        _logger.LogInformation("Created subscription '{SubscriptionName}' on topic '{TopicName}'{AutoDelete}.", entity.SubscriptionName, entity.EntityPath, isInstanceScoped ? " (auto-delete on idle)" : "");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to ensure subscription '{SubscriptionName}' on topic '{TopicName}'.", entity.SubscriptionName, entity.EntityPath);
                }
            }
        }
    }
}