namespace Comharte.Kernel.Components.Repository.Database.Migrations;

public class DomainDatabaseMigrationContext : DbContext
{
    private readonly DomainDatabaseMigrationContextOptions _options;

    internal DomainDatabaseMigrationContext(DomainDatabaseMigrationContextOptions options)
        : base(options.ContextOptions)
    {
        _options = options;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        foreach (var assembly in _options.EntityConfigurationAssemblies)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(assembly);
        }

        if (!string.IsNullOrEmpty(_options.DefaultSchema))
        {
            modelBuilder.HasDefaultSchema(_options.DefaultSchema);
        }
    }
}