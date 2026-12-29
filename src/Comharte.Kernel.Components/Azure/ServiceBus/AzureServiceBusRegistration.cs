namespace Comharte.Kernel.Components.Azure.ServiceBus;

public static class AzureServiceBusRegistration
{
    public static IServiceCollection AddAzureServiceBus(this IServiceCollection services, IConfiguration configuration)
    {
        if (configuration.TryGetSectionValue<AzureServiceBusConfiguration>(out var config))
        {
            config.Validate();
        }
        else
        {
            config = new AzureServiceBusConfiguration();
        }

        services.ThrowIfRegistered<AzureServiceBusInitializer>()
            .ThrowIfDependencyNotRegistered<IAzureIdentity, AzureServiceBusInitializer>()
            .AddSingleton(config)
            .AddSingleton<AzureServiceBusClientFactory>()
            .AddSingleton<IComponentCachedFactory<AzureServiceBusClient, string>>(sp => sp.GetRequiredService<AzureServiceBusClientFactory>())
            .AddSingleton<AzureServiceBusSenderFactory>()
            .AddSingleton<IAzureServiceBusSenderFactory>(sp => sp.GetRequiredService<AzureServiceBusSenderFactory>())
            .AddSingleton<IComponentCachedFactory<AzureServiceBusSender, string>>(sp => sp.GetRequiredService<AzureServiceBusSenderFactory>())
            .AddSingleton<AzureServiceBusProcessorErrorHandler>()
            .AddSingleton<IAzureServiceBusProcessorErrorHandler>(sp => sp.GetRequiredService<AzureServiceBusProcessorErrorHandler>())
            .AddSingleton<AzureServiceBusProcessorFactory>()
            .AddSingleton<IComponentCachedFactory<AzureServiceBusProcessor, string>>(sp => sp.GetRequiredService<AzureServiceBusProcessorFactory>())
            .AddSingleton<AzureServiceBusInitializer>();

        return services;
    }

    public static async Task RunAzureServiceBus(this IHost host)
    {
        var initializer = host.Services.GetRequiredService<AzureServiceBusInitializer>();
        var lifetime = host.Services.GetRequiredService<IHostApplicationLifetime>();
        await initializer.Initialize(lifetime.ApplicationStopping);
    }
}