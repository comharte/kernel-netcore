namespace Comharte.Kernel.Infrastructure.EventServices.Routing;

public interface IEventSubjectBuilder
{
    public IEnumerable<EventSubjects> BuildSubjects(IEnumerable<string> eventTypes);
}

public interface IEventSubjectBuilderCollection
{
    public IEventSubjectBuilderCollection ClearDefaultSubjects(string eventType);

    public IEventSubjectBuilderCollection AddSubject(string eventType, string subject);
}

public abstract class EventSubjectBuilder : IEventSubjectBuilder, IEventSubjectBuilderCollection
{
    private readonly HashSet<string> _clearedDefaultSubjects = [];

    private readonly Dictionary<string, HashSet<string>> _customSubjects = [];

    public IEventSubjectBuilderCollection AddSubject(string eventType, string subject)
    {
        if (!_customSubjects.TryGetValue(eventType, out var subjects))
        {
            subjects = [];
            _customSubjects[eventType] = subjects;
        }

        subjects.Add(subject);

        return this;
    }

    private HashSet<string> GetCustomSubjects(string eventType)
        => _customSubjects.TryGetValue(eventType, out var subjects)
        ? subjects
        : [];

    private HashSet<string> GetDefaultSubjects(string eventType)
        => _clearedDefaultSubjects.Contains(eventType)
        ? []
        : [eventType];

    private HashSet<string> GetSubjects(string eventType)
        => [.. GetCustomSubjects(eventType), .. GetDefaultSubjects(eventType)];

    public IEnumerable<EventSubjects> BuildSubjects(IEnumerable<string> eventTypes)
        => eventTypes.Select(et => new EventSubjects() { EventType = et, Subjects = GetSubjects(et) });

    public IEventSubjectBuilderCollection ClearDefaultSubjects(string eventType)
    {
        _clearedDefaultSubjects.Add(eventType);
        return this;
    }
}