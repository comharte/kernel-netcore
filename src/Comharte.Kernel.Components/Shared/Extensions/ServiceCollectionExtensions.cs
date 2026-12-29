namespace Comharte.Kernel.Components.Shared.Extensions;

public static class ServiceCollectionExtensions
{
    public static bool IsRegistered<TService>(this IServiceCollection services)
        => services.Any(x => x.ServiceType == typeof(TService));

    public static IServiceCollection ThrowIfRegistered<TService>(this IServiceCollection services)
    {
        if (services.IsRegistered<TService>())
        {
            throw new ConfigurationException($"Service of type {typeof(TService).FullName} is already registered.");
        }

        return services;
    }

    public static IServiceCollection ThrowIfDependencyNotRegistered<TDependency, TService>(this IServiceCollection services)
        where TDependency : class
        where TService : class
    {
        if (!services.IsRegistered<TDependency>())
        {
            throw new ConfigurationException($"Service of type {typeof(TDependency).FullName} is not registered, but is required by {typeof(TService).FullName}.");
        }
        return services;
    }

    public static IServiceCollection EnsureSingleRegistration<TMarker>(this IServiceCollection services)
        where TMarker : class
        => services
            .ThrowIfRegistered<TMarker>()
            .AddSingleton<TMarker>();
}