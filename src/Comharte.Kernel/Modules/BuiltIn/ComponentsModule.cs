namespace Comharte.Kernel.Modules.BuiltIn;

internal class ComponentsModule : ServiceRunnerModule
{
    public override async Task ConfigureHost(IHost host, IServiceRegistrationOptions optionHandler)
    {
        await host.UseRepository();
        await host.RunAzureServiceBus();
    }

    public override void ConfigureRegistrationOptionsBuilders(IServiceRegistrationOptionsRegistry optionHandler, IConfiguration configuration)
    {
        var azureIdentityProvider = configuration.CreateAzureIdentityProvider(null, out var azureIdentityRegistrationResult);

        if (!azureIdentityRegistrationResult.IsDefaultProvider)
        {
            optionHandler.AddOptionsBuilder<CacheRegistration.Options>(options =>
            {
                options.TokenCredential = azureIdentityProvider.Default.Credentials;
            });
        }
    }

    public override void RegisterServices(IServiceCollection services, IConfiguration configuration, IServiceRegistrationOptions registrationOptions)
    {
        services
            .AddTime()
            .AddExecution()
            .AddIdentityProvider()
            .AddThreading()
            .AddHttpWellKnownHeadersDefaultsIfNotRegistered()
            .AddDistributedCache(configuration, registrationOptions.GetOptionsBuilder<CacheRegistration.Options>())
            .AddHttpClients(configuration, registrationOptions.GetOptionsBuilder<HttpClientsRegistration.Options>())
            .AddAzureIdentity(configuration, null, out var azureIdentityRegistrationResult)
            .AddAzureBlobStorage(configuration)
            .AddAzureServiceBus(configuration)
            .AddRepository(configuration, registrationOptions.GetOptionsBuilder<RepositoryRegistration.Options>(), out var repositoryRegistrationResult);

        if (azureIdentityRegistrationResult.IsDefaultProvider)
        {
            registrationOptions.DiagnosticLogger.LogWarning("Azure Identity configuration section 'AzureIdentity' not found. Using default identity provider with 'Default' authentication type.");
        }

        if (!repositoryRegistrationResult.DatabaseAvailable)
        {
            registrationOptions.DiagnosticLogger.LogWarning("Database connection not available. Domain database context will be unavailable.");
        }
    }
}