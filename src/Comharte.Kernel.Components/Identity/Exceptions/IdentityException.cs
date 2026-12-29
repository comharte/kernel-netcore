namespace Comharte.Kernel.Components.Identity.Exceptions;

public class IdentityException : AccessDeniedException
{
    public IdentityException(string message, Exception? innerException = null)
        : base(message, innerException)
    { }
}
