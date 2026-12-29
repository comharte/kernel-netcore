namespace Comharte.Kernel.Components.Azure.ServiceBus.Clients;

internal class AzureServiceBusClientFactory : ComponentCachedFactory<AzureServiceBusClient, string>
{
    private readonly IAzureIdentity _identity;

    public AzureServiceBusClientFactory(IAzureIdentity identity)
    {
        _identity = identity;
    }

    protected override AzureServiceBusClient Create(string key)
        => new(key, _identity.Credentials, new ServiceBusClientOptions());

    protected override bool IsValid(AzureServiceBusClient component)
        => !component.IsClosed;
}
