namespace Comharte.Kernel;

public interface IServiceRegistrationOptionsRegistry
{
    IServiceRegistrationOptionsRegistry AddOptionsBuilder<TOptions>(Action<TOptions> optionsBuilder)
        where TOptions : class;
}

public interface IServiceRegistrationOptions
{
    Action<TOptions>? GetOptionsBuilder<TOptions>()
        where TOptions : class;

    public ILogger DiagnosticLogger { get; }
}

public class ServiceRegistrationContext : IServiceRegistrationOptionsRegistry, IServiceRegistrationOptions
{
    private readonly Dictionary<Type, object> _optionsBuilders = [];

    internal ServiceRegistrationContext(ServiceMode mode, ILogger diagnosticLogger)
    {
        Mode = mode;
        DiagnosticLogger = diagnosticLogger;
    }

    public IServiceRegistrationOptionsRegistry AddOptionsBuilder<TOptions>(Action<TOptions> optionsBuilder)
        where TOptions : class
    {
        var existing = GetOptionsBuilder<TOptions>() ?? (_ => { });
        existing += optionsBuilder;
        _optionsBuilders[typeof(TOptions)] = existing;
        return this;
    }

    public Action<TOptions>? GetOptionsBuilder<TOptions>()
        where TOptions : class
    {
        if (_optionsBuilders.TryGetValue(typeof(TOptions), out var obj))
            return (Action<TOptions>)obj;
        return null;
    }

    public ILogger DiagnosticLogger { get; }
    public ServiceMode Mode { get; }
}
