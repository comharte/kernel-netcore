namespace Comharte.Kernel.Components.Shared.Exceptions;

public class InvalidRequestException : ServiceException
{
    private readonly List<string> _reasons = [];

    public InvalidRequestException(string message, IReadOnlyDictionary<string, string>? messageParameters, Exception? innerException = null)
        : base(message, messageParameters, innerException)
    { }

    public InvalidRequestException(string message, Exception? innerException = null)
        : this(message, null, innerException)
    { }

    public InvalidRequestException(IEnumerable<string> reasons, Exception? innerException = null)
        : this(string.Join("; ", reasons), null, innerException)
    {
        AddReasons(reasons);
    }

    protected void AddReason(string reason)
        => _reasons.Add(reason);
    protected void AddReasons(IEnumerable<string> reasons)
        => _reasons.AddRange(reasons);

    public IReadOnlyList<string> Reasons => _reasons.AsReadOnly();
}