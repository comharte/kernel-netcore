namespace Comharte.Kernel.Infrastructure.EventServices.Routing;

public record EventRouting
{
    public required string EventType { get; init; }

    public required IReadOnlyCollection<EventRoute> Routes { get; init; }
}

public record EventRoute
{
    public required string Type { get; init; }

    public required string Path { get; init; }
}