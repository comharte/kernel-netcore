namespace Comharte.Kernel.Components.EventStore;

public interface IEventStoreConsumer
{
    bool TryDequeue([MaybeNullWhen(false)] out object eventData);
}
