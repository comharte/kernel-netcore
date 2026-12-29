namespace Comharte.Kernel.Components.Azure.ServiceBus.Senders;

internal class AzureServiceBusSender : IAzureServiceBusSender
{
    private readonly ServiceBusSender _sender;

    public AzureServiceBusSender(ServiceBusSender sender)
    {
        _sender = sender;
    }

    public bool IsClosed => _sender.IsClosed;

    public Task SendMessageAsync(ServiceBusMessage message, CancellationToken cancellationToken)
        => _sender.SendMessageAsync(message, cancellationToken);

    public Task SendMessagesAsync(ServiceBusMessageBatch message, CancellationToken cancellationToken)
        => _sender.SendMessagesAsync(message, cancellationToken);

    public ValueTask<ServiceBusMessageBatch> CreateMessageBatchAsync(CancellationToken cancellationToken)
        => _sender.CreateMessageBatchAsync(cancellationToken);
}
