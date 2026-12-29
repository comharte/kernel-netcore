namespace Comharte.Kernel.Components.Tests.Unit.Agents.Repository;

internal static class TestContextFactory
{
    public static DomainDatabaseContext Create()
        => new(CreateOptions());

    public static (DomainDatabaseContext Context, DomainDatabaseContextAccessor Accessor) CreateWithAccessor()
    {
        var options = CreateOptions();
        var context = new DomainDatabaseContext(options);
        return (context, new DomainDatabaseContextAccessor(context, options));
    }

    private static DomainDatabaseOptions CreateOptions()
    {
        var contextOptions = new DbContextOptionsBuilder<DomainDatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        return new DomainDatabaseOptions(contextOptions, [typeof(TestEntityConfiguration).Assembly]);
    }
}
