namespace Comharte.Kernel.Components.Repository.Database.Migrations;

internal class DomainDatabaseMigrationContextOptions : DomainDatabaseOptions<DomainDatabaseMigrationContext>
{
    public static DomainDatabaseMigrationContextOptions CreateForMigration(
        Assembly migrationsAssembly,
        IEnumerable<Assembly> entityConfigurationAssemblies,
        string? defaultSchema = null)
        => new(new DbContextOptionsBuilder<DomainDatabaseMigrationContext>()
            .UseSqlServer("Server=.;Database=DesignTimeDb;Trusted_Connection=True;",
                sql => sql.MigrationsAssembly(migrationsAssembly.FullName))
            .Options, entityConfigurationAssemblies, defaultSchema);

    public DomainDatabaseMigrationContextOptions(DbContextOptions<DomainDatabaseMigrationContext> contextOptions,
        IEnumerable<Assembly> entityConfigurationAssemblies,
        string? defaultSchema = null)
        : base(contextOptions, [.. entityConfigurationAssemblies], defaultSchema)
    { }
}