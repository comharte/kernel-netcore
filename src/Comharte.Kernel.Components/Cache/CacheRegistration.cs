namespace Comharte.Kernel.Components.Cache;

public static class CacheRegistration
{
    public class Options
    {
        public Options(Action<Options>? configure = null)
        {
            configure?.Invoke(this);
        }

        /// <summary>
        /// Token credential for Managed Identity authentication with Azure Cache for Redis.
        /// Required when the <c>Cache:Endpoint</c> configuration key is set.
        /// </summary>
        public TokenCredential? TokenCredential { get; set; }
    }

    public static IServiceCollection AddInMemoryCache(this IServiceCollection services)
        => services
            .ThrowIfRegistered<IInMemoryCache>()
            .AddMemoryCache()
            .AddSingleton<IInMemoryCache, InMemoryCache>();

    public static IServiceCollection AddDistributedCache(this IServiceCollection services, IConfiguration configuration, Action<Options>? configureOptions = null)
    {
        services.ThrowIfRegistered<IDistributedCache>();

        var options = new Options(configureOptions);

        if (configuration.TryGetSectionValue<CacheConfiguration>(out var cacheConfig))
        {
            cacheConfig.Validate();

            services.AddStackExchangeRedisCache(redisOptions =>
            {
                var configOptions = ConfigurationOptions.Parse(cacheConfig.ConnectionString);

                if (cacheConfig.UseAzureCacheForRedis)
                {
                    if (options.TokenCredential is null)
                        throw new ConfigurationException("TokenCredential is required when UseAzureCacheForRedis is true.");

                    configOptions.Ssl = true;
                    configOptions.AbortOnConnectFail = false;
                    AzureCacheForRedis.ConfigureForAzureWithTokenCredentialAsync(configOptions, options.TokenCredential)
                        .GetAwaiter().GetResult();
                }

                redisOptions.ConfigurationOptions = configOptions;
            });
        }
        else
        {
            services.AddDistributedMemoryCache();
        }

        return services.AddSingleton<IDistributedCache, DistributedCache>();
    }
}
