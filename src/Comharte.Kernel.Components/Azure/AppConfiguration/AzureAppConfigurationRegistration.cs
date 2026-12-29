namespace Comharte.Kernel.Components.Azure.AppConfiguration;

public static class AzureAppConfigurationRegistration
{
    public static IHostApplicationBuilder AddAzureAppConfiguration(this IHostApplicationBuilder hostBuilder)
    {
        if (!hostBuilder.Configuration.TryGetSectionValue<AzureAppConfigurationConfiguration>(out var config))
        {
            return hostBuilder;
        }

        config.Validate();

        var credentials = hostBuilder.Configuration
            .CreateAzureIdentityProvider()
            .Default
            .Credentials;

        hostBuilder.Configuration.AddAzureAppConfiguration(options =>
        {
            options.Connect(new Uri(config.Endpoint), credentials);

            options.ConfigureKeyVault(kvOptions =>
            {
                kvOptions.SetCredential(credentials);
            });

            if (config.Filters.Count == 0)
            {
                options.Select(KeyFilter.Any, LabelFilter.Null);
            }
            else
            {
                foreach (var filter in config.Filters)
                {
                    var keyPrefix = filter.Key?.TrimEnd('/');
                    var keyFilter = string.IsNullOrEmpty(keyPrefix) ? KeyFilter.Any : $"{keyPrefix}/*";
                    options.Select(keyFilter, filter.Label ?? LabelFilter.Null);

                    if (!string.IsNullOrEmpty(keyPrefix))
                    {
                        options.TrimKeyPrefix($"{keyPrefix}/");
                    }
                }
            }
        });

        return hostBuilder;
    }
}
