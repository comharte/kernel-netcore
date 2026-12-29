namespace Comharte.Kernel.Components.Azure.ServiceBus.Clients;

internal class AzureServiceBusClient : ServiceBusClient
{
    public AzureServiceBusClient(string fullyQualifiedNamespace, TokenCredential credential, ServiceBusClientOptions options)
        : base(fullyQualifiedNamespace, credential, options)
    { }
}
