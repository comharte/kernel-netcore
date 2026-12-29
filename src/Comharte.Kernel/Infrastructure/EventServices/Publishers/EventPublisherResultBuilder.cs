namespace Comharte.Kernel.Infrastructure.EventServices.Publishers;

public interface IEventPublisherResultBuilder
{
    public void AddCompleted(IEventIdentifier eventIdentifier);

    public void AddFailuer(EventPublisherFailuer failuer);

    public void AddFailuers(IEnumerable<EventPublisherFailuer> failuers);
}

public static class IEventPublisherResultBuilderExtensions
{
    public static void AddInternalPublisherFailuers(this IEventPublisherResultBuilder builder, IEnumerable<IEventIdentifier> eventIdentifiers, string? path = null)
    {
        foreach (var eventIdentifier in eventIdentifiers)
        {
            builder.AddInternalPublisherFailuer(eventIdentifier, path);
        }
    }

    public static void AddInternalPublisherFailuer(this IEventPublisherResultBuilder builder, IEventIdentifier eventIdentifier, string? path = null)
        => builder.AddFailuer(new EventPublisherFailuer(eventIdentifier, EventPublisherFailuer.WellKnownReasons.INTERNAL_PUBLISHER_ERROR, path));

    public static void AddRouteNotFoundFailuer(this IEventPublisherResultBuilder builder, IEventIdentifier eventIdentifier)
        => builder.AddFailuer(new EventPublisherFailuer(eventIdentifier, EventPublisherFailuer.WellKnownReasons.ROUTE_NOT_FOUND));

    public static void AddSubjectNotFoundFailuer(this IEventPublisherResultBuilder builder, IEventIdentifier eventIdentifier)
        => builder.AddFailuer(new EventPublisherFailuer(eventIdentifier, EventPublisherFailuer.WellKnownReasons.SUBJECT_NOT_FOUND));

    public static void AddCompleted(this IEventPublisherResultBuilder builder, IEnumerable<IEventIdentifier> eventIdentifiers)
    {
        foreach (var eventIdentifier in eventIdentifiers)
        {
            builder.AddCompleted(eventIdentifier);
        }
    }
}

internal class EventPublisherResultBuilder : IEventPublisherResultBuilder
{
    private readonly List<EventPublisherFailuer> _failuers = [];

    private readonly HashSet<IEventIdentifier> _completed = [];

    private EventPublisherResult? _results;

    public EventPublisherResultBuilder()
    {
    }

    public bool IsBuilt => _results != null;

    private void ThrowIfBuilt()
    {
        if (IsBuilt)
        {
            throw new InternalServiceException("Results already built.");
        }
    }

    public void AddFailuer(EventPublisherFailuer failuer)
    { ThrowIfBuilt(); _failuers.Add(failuer); }

    public void AddFailuers(IEnumerable<EventPublisherFailuer> failuers)
    { ThrowIfBuilt(); _failuers.AddRange(failuers); }

    public void AddCompleted(IEventIdentifier eventIdentifier)
    { ThrowIfBuilt(); _completed.Add(eventIdentifier); }

    public EventPublisherResult Build()
    {
        if (_results != null)
        {
            return _results;
        }

        var failedEventIds = _failuers.Select(f => f.EventIdentifier.EventId).ToHashSet();
        return _results = new()
        {
            Completed = _completed.Where(c => !failedEventIds.Contains(c.EventId)).ToHashSet(),
            Failed = _failuers.Select(f => f.EventIdentifier).Where(fi => !_completed.Contains(fi)).ToHashSet(),
            PartiallyFailed = _failuers.Select(f => f.EventIdentifier).Where(fi => _completed.Contains(fi)).ToHashSet(),
            Failuers = _failuers
        };
    }
}

internal record EventPublisherResult
{
    public required IReadOnlyCollection<IEventIdentifier> Completed { get; init; }

    public required IReadOnlyCollection<IEventIdentifier> Failed { get; init; }

    public required IReadOnlyCollection<IEventIdentifier> PartiallyFailed { get; init; }

    public required IReadOnlyCollection<EventPublisherFailuer> Failuers { get; init; }
}