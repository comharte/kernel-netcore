namespace Comharte.Kernel.Components.Repository;

public static class RepositoryRegistration
{
    public class Options
    {
        private bool? _databaseAvailable;

        public Options(Action<Options>? configure = null)
        {
            EnableEventOutboxMigration = true;
            RemoveEventOutboxMessageOnSuccess = true;
            configure?.Invoke(this);
        }

        public void AddEntityConfigurationAssemblies(params Assembly[] assemblies)
        {
            foreach (var assembly in assemblies)
            {
                EntityConfigurationAssemblies.Add(assembly);
            }
        }

        public void AddEntityConfigurationAssembly<TTypeFromAssembly>()
            => AddEntityConfigurationAssemblies(typeof(TTypeFromAssembly).Assembly);

        public bool EnableEventOutboxMigration { get; set; }

        public bool RemoveEventOutboxMessageOnSuccess { get; set; }

        public bool UseMigration { get; set; } = false;

        public string? DefaultSchema { get; set; }

        internal HashSet<Assembly> EntityConfigurationAssemblies { get; } = [];

        internal void SetDatabaseAvailable(bool available)
            => _databaseAvailable = available;

        public bool IsDatabaseAvailable()
            => _databaseAvailable ?? throw new ConfigurationRuntimeException("Database availability has not been determined yet. Ensure that the repository has been registered and the database context has been initialized before checking availability.");
    }

    public sealed class Result
    {
        public bool DatabaseAvailable { get; init; }
    }

    public static async Task UseRepository(this IHost host)
    {
        using var scope = host.Services.CreateScope();
        var applicationLifetime = scope.ServiceProvider.GetRequiredService<IHostApplicationLifetime>();

        var eventOutboxContext = scope.ServiceProvider.GetService<EventOutboxMigrationContext>();
        if (eventOutboxContext != null)
        {
            await eventOutboxContext.Database.MigrateAsync(applicationLifetime.ApplicationStopping);
        }

        var domainDatabaseContext = scope.ServiceProvider.GetService<DomainDatabaseMigrationContext>();
        if (domainDatabaseContext != null)
        {
            await domainDatabaseContext.Database.MigrateAsync(applicationLifetime.ApplicationStopping);
        }
    }

    public static IServiceCollection AddRepository(this IServiceCollection services, IConfiguration configuration, Action<Options>? configureOptions, out Result result)
    {
        var options = new Options(configureOptions);

        services.ThrowIfRegistered<IDomainDatabaseContextAccessor>()
            .AddEntityTracker()
            .AddStorageGateway()
            .AddScoped(typeof(IRepository<>), typeof(Repository<>))
            .AddDatabase(configuration, options)
            .AddEvents(configuration, options);

        result = new Result
        {
            DatabaseAvailable = options.IsDatabaseAvailable()
        };

        return services;
    }

    public static DbContextOptions<TContext> CreateDatabaseContextOptions<TContext>(this IConfiguration configuration)
        where TContext : DbContext
        => configuration.CreateDbContextOptions<TContext>(DomainDatabaseOptions.DEFAULT_CONNECTION_STRING_KEY, DomainDatabaseOptions.DEFAULT_COMMAND_TIMEOUT_SECONDS);

    private static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration, Options options)
    {
        if (!configuration.TryCreateDatabaseOptions<DomainDatabaseContext>(false, null, out var contextOptions))
        {
            services.AddSingleton<IDomainDatabaseContextAccessor, DomainDatabaseContextAccessorUnavailable>();
            options.SetDatabaseAvailable(false);
            return services;
        }

        services.AddScoped<DomainDatabaseContext>()
            .AddScoped<IDomainDatabaseContextAccessor, DomainDatabaseContextAccessor>()
            .AddSingleton(new DomainDatabaseOptions(contextOptions, options.EntityConfigurationAssemblies, options.DefaultSchema));

        options.SetDatabaseAvailable(true);

        if (options.UseMigration)
        {
            configuration.TryCreateDatabaseOptions<DomainDatabaseMigrationContext>(true, options.EntityConfigurationAssemblies.First(), out var migrationContextOptions);
            var migrationOptions = new DomainDatabaseMigrationContextOptions(migrationContextOptions!, options.EntityConfigurationAssemblies, options.DefaultSchema);
            services.AddScoped(_ => new DomainDatabaseMigrationContext(migrationOptions));
        }

        return services;
    }

    private static bool TryCreateDatabaseOptions<TContext>(this IConfiguration configuration, bool required, Assembly? migrationAssembly, [MaybeNullWhen(false)] out DbContextOptions<TContext> options)
        where TContext : DbContext
    {
        var optionsCreated = configuration.TryCreateDbContextOptions(
            DomainDatabaseOptions.DEFAULT_CONNECTION_STRING_KEY,
            DomainDatabaseOptions.DEFAULT_COMMAND_TIMEOUT_SECONDS,
            migrationAssembly,
            out options);

        if (!optionsCreated && required)
        {
            throw new ConfigurationRuntimeException($"Failed to create database context options for {typeof(TContext).Name}. Ensure that the connection string '{DomainDatabaseOptions.DEFAULT_CONNECTION_STRING_KEY}' is configured correctly.");
        }

        return optionsCreated;
    }

    private static IServiceCollection AddEntityTracker(this IServiceCollection services)
        => services.AddScoped<IEntityTracker, EntityTracker.EntityTracker>();

    private static IServiceCollection AddEvents(this IServiceCollection services, IConfiguration configuration, Options options)
    {
        if (options.IsDatabaseAvailable())
        {
            var migrationContextOptions = configuration.CreateDbContextOptions<EventOutboxMigrationContext>(DomainDatabaseOptions.DEFAULT_CONNECTION_STRING_KEY, DomainDatabaseOptions.DEFAULT_COMMAND_TIMEOUT_SECONDS, typeof(EventOutboxMigrationContext).Assembly);

            options.AddEntityConfigurationAssembly<EventOutboxMigrationContext>();

            services.AddSingleton(migrationContextOptions);

            if (options.EnableEventOutboxMigration)
            {
                services.AddScoped<EventOutboxMigrationContext>();
            }
        }

        return services
            .AddSingleton(new EventOutboxOptions()
            {
                RemoveEntryOnSuccess = options.RemoveEventOutboxMessageOnSuccess
            })
            .AddScoped<IEventOutboxRepository, EventOutboxRepository>()
            .AddSingleton<IEventOutboxRepositoryFactory, EventOutboxRepositoryFactory>();
    }

    private static IServiceCollection AddStorageGateway(this IServiceCollection services)
        => services.AddScoped<IStorageGateway, StorageGateway.StorageGateway>();
}