namespace Comharte.Kernel.Modules;

public interface IServiceRunnerModuleCompatibility
{
    bool IsCompatibleWith(ServiceMode mode);
}

public interface IServiceRunnerModuleRegistrationOptionsBuilders
{
    void ConfigureRegistrationOptionsBuilders(IServiceRegistrationOptionsRegistry optionsRegistry, IConfiguration configuration);
}

public interface IServiceRunnerModuleServiceRegistration : IServiceRunnerModuleCompatibility
{
    void RegisterServices(IServiceCollection services, IConfiguration configuration, IServiceRegistrationOptions registrationOptions);
}

public interface IServiceRunnerModuleHostConfiguration : IServiceRunnerModuleCompatibility
{
    Task ConfigureHost(IHost host, IServiceRegistrationOptions optionHandler);
}

public interface IServiceRunnerModule
    : IServiceRunnerModuleServiceRegistration
    , IServiceRunnerModuleHostConfiguration
    , IServiceRunnerModuleRegistrationOptionsBuilders;

public class ServiceRunnerModule : IServiceRunnerModule
{
    public virtual Task ConfigureHost(IHost host, IServiceRegistrationOptions optionHandler)
        => Task.CompletedTask;

    public virtual void ConfigureRegistrationOptionsBuilders(IServiceRegistrationOptionsRegistry optionHandler, IConfiguration configuration)
    { }

    public virtual bool IsCompatibleWith(ServiceMode mode)
        => true;

    public virtual void RegisterServices(IServiceCollection services, IConfiguration configuration, IServiceRegistrationOptions optionHandler)
    { }
}
