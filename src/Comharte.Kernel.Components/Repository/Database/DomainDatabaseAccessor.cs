namespace Comharte.Kernel.Components.Repository.Database;

internal interface IDomainDatabaseContextAccessor
{
    public DomainDatabaseContext Context { get; }

    public DomainDatabaseContext CreateNew();
}

internal class DomainDatabaseContextAccessor : IDomainDatabaseContextAccessor
{
    private readonly DomainDatabaseContext _context;
    private readonly DomainDatabaseOptions _options;

    public DomainDatabaseContextAccessor(DomainDatabaseContext context, DomainDatabaseOptions options)
    {
        _context = context;
        _options = options;
    }

    public DomainDatabaseContext Context => _context;

    public DomainDatabaseContext CreateNew() => new(_options);
}

internal class DomainDatabaseContextAccessorUnavailable : IDomainDatabaseContextAccessor
{
    private const string UNAVAILABLE_MESSAGE = "DomainDatabaseContext is unavailable. Ensure that the database connection string is configured correctly.";

    public DomainDatabaseContext Context => throw new ConfigurationRuntimeException(UNAVAILABLE_MESSAGE);

    public DomainDatabaseContext CreateNew() => throw new ConfigurationRuntimeException(UNAVAILABLE_MESSAGE);
}