namespace Comharte.Kernel.Components.Azure.BlobStorage;

public static class AzureBlobStorageRegistration
{
    public static IServiceCollection AddAzureBlobStorage(this IServiceCollection services, IConfiguration configuration)
    {
        if (configuration.TryGetSectionValue<AzureBlobStorageConfiguration>(out var config))
        {
            config.Validate();
        }
        else
        {
            config = new AzureBlobStorageConfiguration();
        }

        return services.ThrowIfRegistered<IAzureBlobStorage>()
            .ThrowIfDependencyNotRegistered<IAzureIdentity, IAzureBlobStorage>()
            .AddSingleton(config)
            .AddSingleton<AzureBlobStorage>()
            .AddSingleton<IAzureBlobStorage>(sp => sp.GetRequiredService<AzureBlobStorage>());
    }
}