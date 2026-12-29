namespace Comharte.Kernel.Infrastructure.EventServices.Publishers.Adapters.AzureServiceBus;

public static class AzureServiceBusBuiltInRoutes
{
    public const string RouteType = "AzureServiceBus";

    public static bool IsAzureServiceBusRoute(this EventRoute route)
        => route.Type == RouteType;

    public static readonly EventRoute GlobalEvents = new() { Type = RouteType, Path = nameof(GlobalEvents) };

    public static readonly EventRoute GlobalAuditEvents = new() { Type = RouteType, Path = nameof(GlobalAuditEvents) };

    public static readonly EventRoute GlobalProcessing = new() { Type = RouteType, Path = nameof(GlobalProcessing) };

    public static readonly EventRoute InternalProcessing = new() { Type = RouteType, Path = nameof(InternalProcessing) };

    public static readonly EventRoute InternalDistributedProcessing = new() { Type = RouteType, Path = nameof(InternalDistributedProcessing) };
}

public static class AzureServiceBusBuiltInRoutesExtensions
{
    public static IEventRoutingBuilderCollection AddAzureServiceBusRoute(this IEventRoutingBuilderCollection collection, string entityType, string route)
        => collection.AddRoute(entityType, new EventRoute() { Type = AzureServiceBusBuiltInRoutes.RouteType, Path = route });

    public static IEventRoutingBuilderCollection AddAzureServiceBusRoute<TEntityType>(this IEventRoutingBuilderCollection collection, string route)
        => collection.AddAzureServiceBusRoute(typeof(TEntityType).FullName ?? throw new ConfigurationException($"Could not find event type for: {typeof(TEntityType).Name}"), route);

    public static IEventRoutingBuilderCollection AddAzureServiceBusGlobalEventsRoute<TEntityType>(this IEventRoutingBuilderCollection collection)
        => collection.AddAzureServiceBusRoute<TEntityType>(AzureServiceBusBuiltInRoutes.GlobalEvents.Path);

    public static IEventRoutingBuilderCollection AddAzureServiceBusGlobalAuditEventsRoute<TEntityType>(this IEventRoutingBuilderCollection collection)
        => collection.AddAzureServiceBusRoute<TEntityType>(AzureServiceBusBuiltInRoutes.GlobalAuditEvents.Path);

    public static IEventRoutingBuilderCollection AddAzureServiceBusGlobalProcessingRoute<TEntityType>(this IEventRoutingBuilderCollection collection)
        => collection.AddAzureServiceBusRoute<TEntityType>(AzureServiceBusBuiltInRoutes.GlobalProcessing.Path);

    public static IEventRoutingBuilderCollection AddAzureServiceBusInternalProcessingRoute<TEntityType>(this IEventRoutingBuilderCollection collection)
        => collection.AddAzureServiceBusRoute<TEntityType>(AzureServiceBusBuiltInRoutes.InternalProcessing.Path);

    public static IEventRoutingBuilderCollection AddAzureServiceBusInternalDistributedProcessingRoute<TEntityType>(this IEventRoutingBuilderCollection collection)
        => collection.AddAzureServiceBusRoute<TEntityType>(AzureServiceBusBuiltInRoutes.InternalDistributedProcessing.Path);
}