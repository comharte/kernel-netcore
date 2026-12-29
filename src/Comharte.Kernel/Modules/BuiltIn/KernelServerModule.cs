namespace Comharte.Kernel.Modules.BuiltIn;

internal class KernelServerModule : ServiceRunnerModule
{
    public override bool IsCompatibleWith(ServiceMode mode)
        => mode.ServerEnabled;

    public override void RegisterServices(IServiceCollection services, IConfiguration configuration, IServiceRegistrationOptions optionHandler)
    {
        services.AddEndpoints(configuration, optionHandler);
    }

    public override Task ConfigureHost(IHost host, IServiceRegistrationOptions optionHandler)
    {
        ((WebApplication)host).RegisterEndpoints(optionHandler);
        return Task.CompletedTask;
    }
}
