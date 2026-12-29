namespace Comharte.Kernel.Infrastructure.EventServices.Routing;

public record EventSubjects
{
    public required string EventType { get; init; }

    public required IReadOnlyCollection<string> Subjects { get; init; }
}