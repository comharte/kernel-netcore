namespace Comharte.Kernel.Components.Azure.Identity;

public static class AzureIdentityRegistration
{
    public sealed class Options
    {
        public Options(Action<Options>? builder)
        {
            UseDefaultIfConfigurationNotFound = true;
            builder?.Invoke(this);
        }

        public bool UseDefaultIfConfigurationNotFound { get; set; }
    }

    public sealed record Result(bool IsDefaultProvider);

    private static AzureIdentityConfiguration CreateAzureIdentityConfiguration(this IConfiguration configuration, Options options, out Result result)
    {
        result = new Result(IsDefaultProvider: false);

        if (!configuration.TryGetSectionValue<AzureIdentityConfiguration>(out var config))
        {
            if (options.UseDefaultIfConfigurationNotFound)
            {
                config = AzureIdentityConfiguration.CreateDefault(new AzureIdentityConfiguration.IdentityModel
                {
                    AuthType = AzureIdentity.GetDefaultFactoryName()
                });

                result = new Result(IsDefaultProvider: true);
            }
            else
            {
                throw new ConfigurationException("Azure Identity configuration section 'AzureIdentity' is required.");
            }
        }
        config.Validate();
        return config;
    }

    public static IAzureIdentityProvider CreateAzureIdentityProvider(this IConfiguration configuration, Action<Options>? builder, out Result result)
        => new AzureIdentityProvider(configuration.CreateAzureIdentityConfiguration(new Options(builder), out result));

    public static IAzureIdentityProvider CreateAzureIdentityProvider(this IConfiguration configuration)
        => new AzureIdentityProvider(configuration.CreateAzureIdentityConfiguration(new Options(null), out _));

    public static IServiceCollection AddAzureIdentity(this IServiceCollection services, IConfiguration configuration, Action<Options>? builder, out Result result)
    {
        services.ThrowIfRegistered<IAzureIdentityProvider>();

        var config = configuration.CreateAzureIdentityConfiguration(new Options(builder), out result);

        services.AddSingleton<AzureIdentityProvider>(_ => new AzureIdentityProvider(config));
        services.AddSingleton<IAzureIdentityProvider>(sp => sp.GetRequiredService<AzureIdentityProvider>());
        services.AddSingleton<IAzureIdentity>(sp => sp.GetRequiredService<AzureIdentityProvider>().Default);

        return services;
    }

    public static IServiceCollection AddAzureIdentity(this IServiceCollection services, IConfiguration configuration)
        => services.AddAzureIdentity(configuration, null, out _);
}