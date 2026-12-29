namespace Comharte.Kernel.Components.Shared.Exceptions;

public class AccessDeniedException : ServiceException
{
    private readonly List<string> _reasons = [];

    public AccessDeniedException(string message, IReadOnlyDictionary<string, string>? messageParameters, Exception? innerException = null)
        : base(message, messageParameters, innerException)
    { }

    public AccessDeniedException(string message, Exception? innerException = null)
        : this(message, null, innerException)
    { }

    protected void AddReason(string reason)
        => _reasons.Add(reason);
    protected void AddReasons(IEnumerable<string> reasons)
        => _reasons.AddRange(reasons);

    public IReadOnlyList<string> Reasons => _reasons.AsReadOnly();
}

public class PolicyAccessDeniedException : AccessDeniedException
{
    private const string MessageFormat = "POLICY_{0}_ACCESS_DENIED";

    private const string PolicyFormat = "{0}_POLICY_VIOLATED";

    public static string FormatMessage(string policy)
        => string.Format(MessageFormat, policy.ToUpperInvariant());

    public static IEnumerable<string> FormatPolicy(IEnumerable<string> policies)
        => policies.Select(policy => string.Format(PolicyFormat, policy.ToUpperInvariant()));

    public PolicyAccessDeniedException(IEnumerable<string> policies, Exception? innerException = null)
        : base(FormatMessage(string.Join("_", policies)), innerException)
    {
        AddReasons(FormatPolicy(policies));
    }

    public PolicyAccessDeniedException(IEnumerable<string> policies, IReadOnlyDictionary<string, string>? messageParameters, Exception? innerException = null)
        : base(FormatMessage(string.Join("_", policies)), messageParameters, innerException)
    {
        AddReasons(FormatPolicy(policies));
    }
}

public class ResourceAccessDeniedException : AccessDeniedException
{
    private const string MessageFormat = "{0}_ACCESS_DENIED";

    private const string ResourceIdentifierParameterName = "Identifier";

    public static string FormatMessage(string resource)
        => string.Format(MessageFormat, resource.ToUpperInvariant());

    public ResourceAccessDeniedException(string resource, Exception? innerException = null)
        : base(FormatMessage(resource), innerException)
    { }

    public ResourceAccessDeniedException(string resource, object identifier, Exception? innerException = null)
        : base(FormatMessage(resource), new Dictionary<string, string> { { ResourceIdentifierParameterName, identifier.ToString() ?? string.Empty } }, innerException)
    { }

    public ResourceAccessDeniedException(string resource, IReadOnlyDictionary<string, string>? messageParameters, Exception? innerException = null)
        : base(FormatMessage(resource), messageParameters, innerException)
    { }
}

public class AccessDeniedException<TResource> : ResourceAccessDeniedException
{
    public AccessDeniedException(Exception? innerException = null)
        : base(typeof(TResource).Name, innerException)
    { }

    public AccessDeniedException(IReadOnlyDictionary<string, string>? messageParameters, Exception? innerException = null)
        : base(typeof(TResource).Name, messageParameters, innerException)
    { }

    public AccessDeniedException(string resource, object identifier, Exception? innerException = null)
        : base(resource, identifier, innerException)
    { }
}