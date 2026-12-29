namespace Comharte.Kernel.Application.Handlers.Mappings;

public static class MappingExtensions
{
    public static TModelData Map<TDomainEntity, TModelData>(this IMapping<TDomainEntity, TModelData> mapping, TDomainEntity domainEntity)
        => mapping.Map([domainEntity]).Single();

    public static async Task<TModelData> MapAsync<TDomainEntity, TModelData>(this IAsyncMapping<TDomainEntity, TModelData> mapping, TDomainEntity domainEntity, CancellationToken cancellationToken)
        => (await mapping.MapAsync([domainEntity], cancellationToken)).Single();
}