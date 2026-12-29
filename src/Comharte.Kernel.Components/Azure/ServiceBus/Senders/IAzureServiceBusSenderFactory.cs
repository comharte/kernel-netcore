namespace Comharte.Kernel.Components.Azure.ServiceBus.Senders;

public interface IAzureServiceBusSenderFactory
{
    IAzureServiceBusSender CreateSender(string key);
}
