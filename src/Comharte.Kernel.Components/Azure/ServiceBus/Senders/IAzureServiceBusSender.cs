namespace Comharte.Kernel.Components.Azure.ServiceBus.Senders;

public interface IAzureServiceBusSender
{
    bool IsClosed { get; }

    Task SendMessageAsync(ServiceBusMessage message, CancellationToken cancellationToken);

    Task SendMessagesAsync(ServiceBusMessageBatch message, CancellationToken cancellationToken);

    ValueTask<ServiceBusMessageBatch> CreateMessageBatchAsync(CancellationToken cancellationToken);
}
