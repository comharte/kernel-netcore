namespace Comharte.Kernel.Components.Repository.Database.Migrations;

public abstract class DomainDatabaseMigrationContextFactory : IDesignTimeDbContextFactory<DomainDatabaseMigrationContext>
{
    private readonly string? _defaultSchema;

    private readonly IEnumerable<Assembly> _entityConfigurationAssemblies;

    protected DomainDatabaseMigrationContextFactory(string? defaultSchema, IEnumerable<Assembly> entityConfigurationAssemblies)
    {
        if (!entityConfigurationAssemblies.Any())
        {
            throw new ArgumentException("At least one assembly must be provided for entity configuration.", nameof(entityConfigurationAssemblies));
        }
        ;

        _defaultSchema = defaultSchema;
        _entityConfigurationAssemblies = entityConfigurationAssemblies;
    }

    protected DomainDatabaseMigrationContextFactory(IEnumerable<Type> entityConfigurationAssembliesTypes, string? defaultSchema = null)
        : this(defaultSchema, entityConfigurationAssembliesTypes.Select(t => t.Assembly))
    { }

    DomainDatabaseMigrationContext IDesignTimeDbContextFactory<DomainDatabaseMigrationContext>.CreateDbContext(string[] args)
        => new(DomainDatabaseMigrationContextOptions.CreateForMigration(GetType().Assembly, _entityConfigurationAssemblies, _defaultSchema));
}