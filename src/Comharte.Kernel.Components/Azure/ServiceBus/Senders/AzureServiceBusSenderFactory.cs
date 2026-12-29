namespace Comharte.Kernel.Components.Azure.ServiceBus.Senders;

internal class AzureServiceBusSenderFactory : ComponentCachedFactory<AzureServiceBusSender, string>, IAzureServiceBusSenderFactory
{
    private readonly AzureServiceBusConfiguration _configuration;

    private readonly IComponentCachedFactory<AzureServiceBusClient, string> _clientFactory;

    public AzureServiceBusSenderFactory(AzureServiceBusConfiguration configuration, IComponentCachedFactory<AzureServiceBusClient, string> clientFactory)
    {
        _configuration = configuration;
        _clientFactory = clientFactory;
    }

    protected override AzureServiceBusSender Create(string key)
    {
        var senderEntity = _configuration.GetSenderEntity(key);
        var client = _clientFactory.Obtain(senderEntity.HostName);
        return new AzureServiceBusSender(client.CreateSender(senderEntity.EntityPath, new ServiceBusSenderOptions()));
    }

    protected override bool IsValid(AzureServiceBusSender component)
        => !component.IsClosed;

    public IAzureServiceBusSender CreateSender(string key)
        => Obtain(key);
}
