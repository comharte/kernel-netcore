namespace Comharte.Kernel.Application.Handlers.Specifications;

public abstract record BaseSpecification<TEntity> : Query<TEntity>
    where TEntity : class
{
    private static bool ThrowIfNotAssignableFrom<TInterface>()
        => !typeof(TInterface).IsAssignableFrom(typeof(TEntity))
        ? throw new InternalServiceCriticalException($"The entity type '{typeof(TEntity).Name}' must implement the interface '{typeof(TInterface).Name}'.")
        : true;
    public static Expression<Func<TEntity, bool>>? CreateFilterByGlobalIds(IEnumerable<Guid>? globalIds)
        => (!ThrowIfNotAssignableFrom<IHasGlobalId>() || globalIds is null || !globalIds.Any()
            ? null
            : entity => globalIds.Contains(((IHasGlobalId)entity).GlobalId));

    public static Expression<Func<TEntity, bool>>? CreateFilterByIds(IEnumerable<int>? ids)
        => (!ThrowIfNotAssignableFrom<IHasId>() || ids is null || !ids.Any()
            ? null
            : entity => ids.Contains(((IHasId)entity).Id));

    public static Expression<Func<TEntity, bool>>? CreateFilterByUniqueCodes(IEnumerable<string>? uniqueCodes)
        => (!ThrowIfNotAssignableFrom<IHasUniqueCode>() || uniqueCodes is null || !uniqueCodes.Any()
            ? null
            : entity => uniqueCodes.Contains(((IHasUniqueCode)entity).UniqueCode));

    public static Expression<Func<TEntity, bool>>? CreateFilterByLastModification(DateTime? lastModification)
        => (!ThrowIfNotAssignableFrom<IHasAudit>() || !lastModification.HasValue
            ? null
            : entity => ((IHasAudit)entity).Audit.ModifiedAt >= lastModification);

    protected BaseSpecification(bool trackEntities = true)
        : base(trackEntities)
    { }

    protected BaseSpecification(BaseQuery baseQuery, bool trackEntities = true)
        : base(trackEntities)
    {
        Page = baseQuery.Page;
        PageSize = baseQuery.PageSize;
        Sorts = baseQuery.Sorts != null ? new Queue<string>(baseQuery.Sorts) : null;
    }
}