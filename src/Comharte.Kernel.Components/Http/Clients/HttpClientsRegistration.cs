namespace Comharte.Kernel.Components.Http.Clients;

public static class HttpClientsRegistration
{
    private sealed class RegistrationMarker;

    public class Options
    {
        internal Options(HttpClientsDelegatingHandlerRegistration handlers, Action<Options>? builder = null)
        {
            DelegatingHandlerRegistration = handlers;
            builder?.Invoke(this);
        }

        internal HttpClientsDelegatingHandlerRegistration DelegatingHandlerRegistration { get; private set; }

        public void AddDelegatingHandler<THandler>(string? dedicatedClient = null)
            where THandler : DelegatingHandler
            => DelegatingHandlerRegistration.AddDelegatingHandler<THandler>(dedicatedClient);

        public void AddDelegatingHandler<THandler>(Func<THandler> handlerFactory, string? dedicatedClient = null)
            where THandler : DelegatingHandler
            => DelegatingHandlerRegistration.AddDelegatingHandler(handlerFactory, dedicatedClient);
    }

    public static IServiceCollection AddHttpClients(this IServiceCollection services, IConfiguration configuration, Action<Options>? builder = null)
    {
        services.EnsureSingleRegistration<RegistrationMarker>();

        var options = new Options(new HttpClientsDelegatingHandlerRegistration(services), builder);
        var configurations = configuration.GetSectionValueOrDefault(HttpClientsConfiguration.DEFAULT);

        services.AddHttpClient();
        services.AddSingleton(configurations);

        foreach (var (clientKey, clientOptions) in configurations)
        {
            services.ConfigureClient(clientKey, clientOptions)
                .ConfigurePrimaryClientHandler(clientOptions)
                .ConfigureResilience(clientOptions)
                .ConfigureDelegatingHandlers(clientKey, options.DelegatingHandlerRegistration);
        }

        return services;
    }

    private static IHttpClientBuilder ConfigureClient(this IServiceCollection services, string key, HttpClientsConfiguration.HttpClientConfiguration options)
    {
        return services.AddHttpClient(key, client =>
        {
            client.BaseAddress = new Uri(options.BaseAddress);

            if (options.Timeout.HasValue)
            {
                client.Timeout = TimeSpan.FromMilliseconds(options.Timeout.Value);
            }
        });
    }

    private static IHttpClientBuilder ConfigurePrimaryClientHandler(this IHttpClientBuilder builder, HttpClientsConfiguration.HttpClientConfiguration configuration)
    {
        builder.ConfigurePrimaryHttpMessageHandler(() =>
        {
            var handler = new HttpClientHandler();

            if (configuration.ByPassServerCertificatValidation.HasValue && configuration.ByPassServerCertificatValidation.Value)
            {
                handler.ServerCertificateCustomValidationCallback = (_, _, _, _) => true;
            }

            return handler;
        });

        return builder;
    }

    private static IHttpClientBuilder ConfigureResilience(this IHttpClientBuilder builder, HttpClientsConfiguration.HttpClientConfiguration configuration)
    {
        if (configuration.CustomResilience == null)
        {
            builder.AddStandardResilienceHandler();
        }
        else
        {
            builder.AddResilienceHandler("default", configure =>
            {
                configure.AddTimeout(TimeSpan.FromMilliseconds(configuration.CustomResilience.Timeout));
                configure.AddRetry(new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = configuration.CustomResilience.MaxRetryAttempts,
                    BackoffType = DelayBackoffType.Exponential,
                    Delay = TimeSpan.FromMilliseconds(configuration.CustomResilience.RetryDelay),
                    UseJitter = configuration.CustomResilience.UseJitter,
                });

                if (configuration.CustomResilience.CircuitBreaker)
                {
                    configure.AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions());
                }
            });
        }

        return builder;
    }

    private static IHttpClientBuilder ConfigureDelegatingHandlers(this IHttpClientBuilder builder, string clientKey, HttpClientsDelegatingHandlerRegistration delegatingHandlerRegistration)
    {
        foreach (var handler in delegatingHandlerRegistration.GetDedicatedClientBuilders(clientKey))
        {
            handler(builder);
        }

        foreach (var handler in delegatingHandlerRegistration.GetGlobalClientBuilders())
        {
            handler(builder);
        }

        return builder;
    }
}
