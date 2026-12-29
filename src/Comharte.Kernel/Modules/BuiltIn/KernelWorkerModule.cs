namespace Comharte.Kernel.Modules.BuiltIn;

internal class KernelWorkerModule : ServiceRunnerModule
{
    public override bool IsCompatibleWith(ServiceMode mode)
        => mode.WorkerEnabled;

    public override void RegisterServices(IServiceCollection services, IConfiguration configuration, IServiceRegistrationOptions optionHandler)
    {
        services.AddWorkerServices(optionHandler);
    }
}
