namespace Comharte.Kernel.Application.Handlers.Mappings;

public interface IAsyncMapping<TDomainEntity, TModelData>
{
    public Task<IReadOnlyCollection<TModelData>> MapAsync(IEnumerable<TDomainEntity> domainEntities, CancellationToken cancellationToken);
}
