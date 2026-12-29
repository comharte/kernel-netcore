namespace Comharte.Kernel.Infrastructure.EventServices.Publishers;

public class EventPublisherFailuer
{
    public static class WellKnownReasons
    {
        public const string ROUTE_NOT_FOUND = nameof(ROUTE_NOT_FOUND);

        public const string SUBJECT_NOT_FOUND = nameof(SUBJECT_NOT_FOUND);

        public const string INTERNAL_PUBLISHER_ERROR = nameof(INTERNAL_PUBLISHER_ERROR);
    }

    public EventPublisherFailuer(IEventIdentifier eventIdentifier, string reason, string? path = null)
    {
        EventIdentifier = eventIdentifier;
        Reason = reason;
        PathDetails = path;
    }

    public IEventIdentifier EventIdentifier { get; private set; }

    public string Reason { get; private set; }

    public string? PathDetails { get; private set; }
}