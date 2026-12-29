namespace Comharte.Kernel.Components.Repository.Events;

public interface IEventOutboxRepositoryFactory
{
    public IEventOutboxRepository Create();
}