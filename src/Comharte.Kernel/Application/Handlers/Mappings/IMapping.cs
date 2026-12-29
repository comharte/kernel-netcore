namespace Comharte.Kernel.Application.Handlers.Mappings;

public interface IMapping<TDomainEntity, TModelData>
{
    public IReadOnlyCollection<TModelData> Map(IEnumerable<TDomainEntity> domainEntities);
}
