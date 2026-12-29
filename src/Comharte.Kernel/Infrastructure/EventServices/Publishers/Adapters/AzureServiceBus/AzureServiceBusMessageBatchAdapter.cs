namespace Comharte.Kernel.Infrastructure.EventServices.Publishers.Adapters.AzureServiceBus;

internal class AzureServiceBusMessageBatchAdapter
{
    public static implicit operator ServiceBusMessageBatch(AzureServiceBusMessageBatchAdapter adapter)
        => adapter._batch;

    private readonly ServiceBusMessageBatch _batch;

    private readonly List<IEventIdentifier> _eventIdentifiers = [];

    public AzureServiceBusMessageBatchAdapter(ServiceBusMessageBatch batch)
    {
        _batch = batch;
    }

    public bool TryAddMessage(AzureServiceBusMessageAdapter message)
    {
        if (_batch.TryAddMessage(message))
        {
            _eventIdentifiers.Add(message.EventIdentifier);
            return true;
        }
        return false;
    }

    public IReadOnlyCollection<IEventIdentifier> EventIdentifiers => _eventIdentifiers;
}