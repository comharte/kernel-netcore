namespace Comharte.Kernel.Components.Repository.Database;

internal class DomainDatabaseOptions<TContext>
    where TContext : DbContext
{
    public const string DEFAULT_CONNECTION_STRING_KEY = "Domain";

    public static TimeSpan DEFAULT_COMMAND_TIMEOUT_SECONDS = TimeSpan.FromSeconds(30);

    private readonly DbContextOptions<TContext> _contextOptions;

    private readonly IReadOnlyCollection<Assembly> _entityConfigurationAssemblies;

    private readonly string? _defaultSchema;

    public DomainDatabaseOptions(DbContextOptions<TContext> contextOptions, IReadOnlyCollection<Assembly> entityConfigurationAssemblies, string? defaultSchema)
    {
        _contextOptions = contextOptions;
        _entityConfigurationAssemblies = [.. entityConfigurationAssemblies];
        _defaultSchema = defaultSchema;
    }

    public DbContextOptions<TContext> ContextOptions => _contextOptions;

    public IReadOnlyCollection<Assembly> EntityConfigurationAssemblies => _entityConfigurationAssemblies;

    public string? DefaultSchema => _defaultSchema;
}

internal class DomainDatabaseOptions : DomainDatabaseOptions<DomainDatabaseContext>
{
    private readonly HashSet<Assembly> _liveAssemblies;

    public DomainDatabaseOptions(DbContextOptions<DomainDatabaseContext> contextOptions,
        HashSet<Assembly> entityConfigurationAssemblies,
        string? defaultSchema = null)
        : base(contextOptions, entityConfigurationAssemblies, defaultSchema)
    {
        _liveAssemblies = entityConfigurationAssemblies;
    }

    public new IReadOnlyCollection<Assembly> EntityConfigurationAssemblies => _liveAssemblies;
}