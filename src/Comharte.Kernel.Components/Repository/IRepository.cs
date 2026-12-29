namespace Comharte.Kernel.Components.Repository;

public interface IRepository<TEntity>
    where TEntity : class
{
    public void Add(TEntity entity);

    public void Add(IEnumerable<TEntity> entities);

    public Task<List<TEntity>> ListAsync(Query<TEntity> query, CancellationToken cancellationToken = default);

    public Task<(List<TEntity>, int)> ListAsyncWithCount(Query<TEntity> query, CancellationToken cancellationToken = default);

    public Task<bool> ExistsAsync(Query<TEntity> query, CancellationToken cancellationToken = default);

    public Task<int> CountAsync(Query<TEntity> query, CancellationToken cancellationToken = default);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public record Query<TEntity>
    where TEntity : class
{
    public Query(bool trackEntities = true)
    {
        TrackEntities = trackEntities;
    }

    public string? Scope { get; init; }

    public Expression<Func<TEntity, bool>>? Filter { get; init; }

    public int? Page { get; init; }

    public int? PageSize { get; init; }

    public Queue<string>? Sorts { get; init; }

    public bool TrackEntities { get; private set; }
}