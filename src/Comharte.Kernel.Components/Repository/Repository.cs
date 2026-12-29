namespace Comharte.Kernel.Components.Repository;

internal class Repository<TEntity> : IRepository<TEntity>
    where TEntity : class
{
    private readonly IDomainDatabaseContextAccessor _databaseAccessor;

    public Repository(IDomainDatabaseContextAccessor databaseAccessor)
    {
        _databaseAccessor = databaseAccessor;
    }

    private IQueryable<TEntity> BuildQuery(Query<TEntity> query)
    {
        var sqlQuery = _databaseAccessor.Context.Select<TEntity>(query.Scope, query.TrackEntities);

        if (query.Filter != null)
        {
            sqlQuery = sqlQuery.Where(query.Filter);
        }

        if (query.Sorts != null && query.Sorts.Count > 0)
        {
            sqlQuery = _databaseAccessor.Context.Sort(sqlQuery, query.Sorts);
        }

        if (query.Page.HasValue
            && query.Page > 0
            && query.PageSize.HasValue
            && query.PageSize > 0)
        {
            sqlQuery = sqlQuery.Skip((query.Page.Value - 1) * query.PageSize.Value).Take(query.PageSize.Value);
        }

        return sqlQuery;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => await _databaseAccessor.Context.SaveChangesAsync(cancellationToken);

    public void Add(TEntity entity)
        => _databaseAccessor.Context.Add(entity);

    public void Add(IEnumerable<TEntity> entities)
        => _databaseAccessor.Context.AddRange(entities);

    public async Task<List<TEntity>> ListAsync(Query<TEntity> query, CancellationToken cancellationToken = default)
        => await BuildQuery(query).ToListAsync(cancellationToken);

    public async Task<(List<TEntity>, int)> ListAsyncWithCount(Query<TEntity> query, CancellationToken cancellationToken = default)
    {
        await using var countContext = _databaseAccessor.CreateNew();

        var countQuery = countContext.Select<TEntity>(query.Scope, trackEntities: false);

        if (query.Filter != null)
            countQuery = countQuery.Where(query.Filter);

        var countTask = countQuery.CountAsync(cancellationToken);
        var itemsTask = BuildQuery(query).ToListAsync(cancellationToken);

        await Task.WhenAll(countTask, itemsTask);

        return (itemsTask.Result, countTask.Result);
    }

    public async Task<bool> ExistsAsync(Query<TEntity> query, CancellationToken cancellationToken = default)
        => await BuildQuery(query).AnyAsync(cancellationToken);

    public async Task<int> CountAsync(Query<TEntity> query, CancellationToken cancellationToken = default)
        => await BuildQuery(query).CountAsync(cancellationToken);
}