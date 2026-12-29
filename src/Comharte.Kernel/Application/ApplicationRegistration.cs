namespace Comharte.Kernel.Application;

public static class ApplicationRegistration
{
    private static readonly Type[] _handlerInterfaceTypes =
    [
        typeof(IRequestHandler<,>),
        typeof(IRequestHandler<>),
        typeof(IRequestAuthorization<>),
        typeof(IRequestValidator<>),
    ];

    private static readonly Type[] _mappingInterfaceTypes =
    [
        typeof(IMapping<,>),
        typeof(IAsyncMapping<,>),
    ];

    public class Options
    {
        private readonly HashSet<Assembly> _applicationAssemblies = [];

        public Options(Action<Options>? builder)
        {
            builder?.Invoke(this);
        }

        internal IReadOnlyCollection<Assembly> ApplicationAssemblies => _applicationAssemblies;

        public void AddApplicationAssembly(Assembly assembly)
            => _applicationAssemblies.Add(assembly);

        public void AddApplicationAssembly<TAnyAssemblyType>()
            => AddApplicationAssembly(typeof(TAnyAssemblyType).Assembly);
    }

    internal static IServiceCollection AddApplication(this IServiceCollection services, IServiceRegistrationOptions optionsConsumer)
    {
        services.ThrowIfRegistered<IApplication>();

        var options = new Options(optionsConsumer.GetOptionsBuilder<Options>());

        services
            .AddScoped<Application>()
            .AddScoped<IApplication>(sp => sp.GetRequiredService<Application>())
            .AddScoped<IApplicationExecutionFactory, ApplicationExecutionFactory>()
            .AddScoped<IApplicationContextBuilder, ApplicationContextBuilder>()
            .AddApplicationAutoRegistrations(options.ApplicationAssemblies)
            .AddOrchestrators(optionsConsumer)
            .AddSingleton<IApplicationWorker, ApplicationWorker>();

        return services;
    }

    private static IServiceCollection AddOrchestrators(this IServiceCollection services, IServiceRegistrationOptions optionsConsumer)
    {
        services.ThrowIfDependencyNotRegistered<IDistributedCache, IIdempotencyOrchestrator>();

        return services
        .AddSingleton(new IdempotencyOptions(optionsConsumer.GetOptionsBuilder<IdempotencyOptions>()))
        .AddScoped<ApplicationEventStore>()
        .AddScoped<IApplicationEventStoreConsumer>(sp => sp.GetRequiredService<ApplicationEventStore>())
        .AddScoped<IApplicationEventStoreProducer>(sp => sp.GetRequiredService<ApplicationEventStore>())
        .AddScoped<IApplicationAuditContextProvider, ApplicationAuditContextProvider>()
        .AddScoped<IApplicationAuditContext>(sp => sp.GetRequiredService<IApplicationAuditContextProvider>().GetCurrent())
        .AddScoped<ITransactionOrchestrator, TransactionOrchestrator>()
        .AddScoped<IAuditOrchestrator, AuditOrchestrator>()
        .AddScoped<IEventsOrchestrator, EventsOrchestrator>()
        .AddScoped<IIdempotencyOrchestrator, IdempotencyOrchestrator>()
        .AddScoped<IApplicationOrchestrators, ApplicationOrchestrators>();
    }

    private static IServiceCollection AddApplicationAutoRegistrations(this IServiceCollection services, IEnumerable<Assembly> assemblies)
    {
        foreach (var type in assemblies.SelectMany(a => a.GetTypes()).Where(t => t is { IsAbstract: false, IsInterface: false }))
        {
            services.AddHandlers(type);
            services.AddMappings(type);
        }

        return services;
    }

    private static IServiceCollection AddMappings(this IServiceCollection services, Type type)
    {
        foreach (var interfaceType in type.GetInterfaces().Where(i => i.IsGenericType))
        {
            var genericDefinition = interfaceType.GetGenericTypeDefinition();

            if (!_mappingInterfaceTypes.Contains(genericDefinition))
                continue;

            services.TryAddScoped(type);
            services.AddScoped(interfaceType, sp => sp.GetRequiredService(type));
        }

        return services;
    }

    private static IServiceCollection AddHandlers(this IServiceCollection services, Type type)
    {
        foreach (var interfaceType in type.GetInterfaces().Where(i => i.IsGenericType))
        {
            var genericDefinition = interfaceType.GetGenericTypeDefinition();

            if (!_handlerInterfaceTypes.Contains(genericDefinition))
                continue;

            services.TryAddScoped(type);
            services.AddScoped(interfaceType, sp => sp.GetRequiredService(type));

            if (genericDefinition == typeof(IRequestHandler<,>))
            {
                var typeArgs = interfaceType.GetGenericArguments();
                var requestType = typeArgs[0];
                var responseType = typeArgs[1];

                var executionInterface = typeof(IRequestExecution<,>).MakeGenericType(requestType, responseType);
                var executionImpl = typeof(RequestExecution<,>).MakeGenericType(requestType, responseType);

                services.TryAddScoped(executionImpl);
                services.AddScoped(executionInterface, sp => sp.GetRequiredService(executionImpl));
            }

            if (genericDefinition == typeof(IRequestHandler<>))
            {
                var requestType = interfaceType.GetGenericArguments()[0];
                var requestKey = requestType.FullName
                    ?? throw new ConfigurationException($"Empty request key for type: {requestType.Name}");

                var executionImpl = typeof(RequestVoidExecution<>).MakeGenericType(requestType);

                services.TryAddScoped(executionImpl);
                services.AddKeyedScoped(typeof(IRequestVoidExecution), requestKey, (sp, _) => sp.GetRequiredService(executionImpl));

                if (requestType.BaseType is { } baseType && typeof(IEvent).IsAssignableFrom(baseType))
                {
                    var baseKey = baseType.FullName
                        ?? throw new ConfigurationException($"Empty request key for type: {baseType.Name}");

                    services.AddKeyedScoped(typeof(IRequestVoidExecution), baseKey, (sp, _) => sp.GetRequiredService(executionImpl));
                }
            }
        }

        return services;
    }
}