namespace Comharte.Kernel.Infrastructure;

public static class InfrastructureRegistration
{
    public class Options
    {
        private readonly HashSet<Assembly> _infrastructureAssemblies = [];

        public Options(Action<Options>? builder)
        {
            builder?.Invoke(this);
        }

        internal IReadOnlyCollection<Assembly> InfrastructureAssemblies => _infrastructureAssemblies;

        public void AddInfrastructureAssembly(Assembly assembly)
            => _infrastructureAssemblies.Add(assembly);

        public void AddInfrastructureAssembly<TAnyAssemblyType>()
            => AddInfrastructureAssembly(typeof(TAnyAssemblyType).Assembly);
    }

    internal static IServiceCollection AddInfrastructure(this IServiceCollection services, IServiceRegistrationOptions optionsConsumer)
    {
        services.ThrowIfRegistered<IEntityTracker>();
        services.ThrowIfDependencyNotRegistered<IAzureBlobStorage, IFiles>();
        services.ThrowIfDependencyNotRegistered<IAzureServiceBusSenderFactory, IEventPublisher>();

        var options = new Options(optionsConsumer.GetOptionsBuilder<Options>());

        services
            .AddScoped<IEntityTracker, EntityTracker.EntityTrackerAdapter>()
            .AddScoped<IStorageGateway, StorageGateway.StorageGatewayAdapter>()
            .AddSingleton<IFiles, FilesAdapter>()
            .AddEventService(options, optionsConsumer);

        return services;
    }

    private static IServiceCollection AddEventService(this IServiceCollection services, Options options, IServiceRegistrationOptions optionsConsumer)
    {
        services
            .AddSingleton(new EventServiceOptions(optionsConsumer.GetOptionsBuilder<EventServiceOptions>()))
            .AddSingleton<IEventMapping, EventMapping>()
            .AddSingleton<IEventServiceWorker, EventServiceWorker>()
            .AddScoped<IEventService, EventService>()
            .AddSingleton<IEventPublisher, AzureServiceBusSenderPublisherAdapter>();

        foreach (var type in options.InfrastructureAssemblies
            .SelectMany(a => a.GetTypes())
            .Where(t => t is { IsAbstract: false, IsInterface: false }))
        {
            if (type.IsAssignableTo(typeof(IEventRoutingBuilder)))
                services.AddSingleton(typeof(IEventRoutingBuilder), type);

            if (type.IsAssignableTo(typeof(IEventSubjectBuilder)))
                services.AddSingleton(typeof(IEventSubjectBuilder), type);
        }

        return services;
    }
}