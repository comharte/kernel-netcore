namespace Comharte.Kernel.Components.Azure.KeyVault;

public static class AzureKeyVaultRegistration
{
    public static IHostApplicationBuilder AddAzureKeyVaultConfiguration(this IHostApplicationBuilder hostBuilder)
    {
        if (!hostBuilder.Configuration.TryGetSectionValue<AzureKeyVaultConfiguration>(out var config))
        {
            return hostBuilder;
        }

        config.Validate();

        var credentials = hostBuilder.Configuration
            .CreateAzureIdentityProvider()
            .Default
            .Credentials;

        foreach (var kvConfig in config.Values)
        {
            hostBuilder.Configuration.AddAzureKeyVault(
                new Uri(kvConfig.VaultUri),
                credentials,
                new AzureKeyVaultSecretManager(kvConfig.Prefixes));
        }

        return hostBuilder;
    }
}
