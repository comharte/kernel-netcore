namespace Comharte.Kernel.Components.Repository.Events;

internal class EventOutboxRepositoryFactory : IEventOutboxRepositoryFactory
{
    private readonly DomainDatabaseOptions? _domainDatabaseOptions;

    private readonly EventOutboxOptions? _eventOutboxOptions;

    public EventOutboxRepositoryFactory(IServiceProvider serviceProvider)
    {
        _domainDatabaseOptions = serviceProvider.GetService<DomainDatabaseOptions>();
        _eventOutboxOptions = serviceProvider.GetService<EventOutboxOptions>();
    }

    public IEventOutboxRepository Create()
        => (_domainDatabaseOptions == null || _eventOutboxOptions == null)
        ? throw new ConfigurationRuntimeException("Required options are not available.")
        : new EventOutboxRepository(new DomainDatabaseContextAccessor(new DomainDatabaseContext(_domainDatabaseOptions), _domainDatabaseOptions), _eventOutboxOptions);
}