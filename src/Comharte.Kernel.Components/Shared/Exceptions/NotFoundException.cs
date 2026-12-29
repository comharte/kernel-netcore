namespace Comharte.Kernel.Components.Shared.Exceptions;

public class NotFoundException : ServiceException
{
    private const string MessageFormat = "{0}_NOT_FOUND";

    private const string ResourceIdentifierParameterName = "Identifier";

    public static string FormatMessage(string resource)
        => string.Format(MessageFormat, resource.ToUpperInvariant());

    public NotFoundException(string message, Exception? innerException = null)
        : base(message, innerException)
    { }

    public NotFoundException(string resource, object identifier, Exception? innerException = null)
        : base(FormatMessage(resource), new Dictionary<string, string> { { ResourceIdentifierParameterName, identifier.ToString() ?? string.Empty } }, innerException)
    { }
}

public class NotFoundException<TResource> : NotFoundException
{
    public NotFoundException(Exception? innerException = null)
        : base(FormatMessage(typeof(TResource).Name), innerException)
    { }

    public NotFoundException(object identifier, Exception? innerException = null)
        : base(typeof(TResource).Name, identifier, innerException)
    { }
}
