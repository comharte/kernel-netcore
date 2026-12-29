namespace Comharte.Kernel.Components.Shared.Exceptions;

public class ConfigurationRuntimeException : Exception
{
    public ConfigurationRuntimeException(string message)
        : base(message)
    {
    }
}