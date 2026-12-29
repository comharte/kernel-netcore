namespace Comharte.Kernel.Modules.BuiltIn;

internal class KernelModule : ServiceRunnerModule
{
    public override void RegisterServices(IServiceCollection services, IConfiguration configuration, IServiceRegistrationOptions optionHandler)
    {
        services
            .AddApplication(optionHandler)
            .AddInfrastructure(optionHandler)
            .AddMessaging();
    }
}
