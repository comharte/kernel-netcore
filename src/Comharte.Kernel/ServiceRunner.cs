namespace Comharte.Kernel;

public class ServiceRunner
{
    public static ServiceRunner Create(string[] args, params IConfigurationSource[] configurationSources)
        => new(null, args, configurationSources);

    public static ServiceRunner Create(ServiceMode runMode, string[] args, params IConfigurationSource[] configurationSources)
        => new(runMode, args, configurationSources);

    private const string SERVICE_MODE_CONFIGURATION_KEY = "SERVICE_RUN_AS";

    private readonly Queue<IServiceRunnerModuleServiceRegistration> _serviceRegistrations;
    private readonly Queue<IServiceRunnerModuleRegistrationOptionsBuilders> _serviceRegistrationOptionsBuilders;
    private readonly Queue<IServiceRunnerModuleHostConfiguration> _hostConfigurations;
    private readonly ServiceMode _mode;
    private readonly IHostApplicationBuilder _hostBuilder;
    private readonly Func<IHost> _hostFactory;
    private readonly ServiceRegistrationContext _registrationContext;

    private ServiceRunner(ServiceMode? runMode, string[] args, params IConfigurationSource[] configurationSources)
    {
        _serviceRegistrations = [];
        _serviceRegistrationOptionsBuilders = [];
        _hostConfigurations = [];

        _mode = runMode ?? ServiceMode.Find(Environment.GetEnvironmentVariable(SERVICE_MODE_CONFIGURATION_KEY));
        if (!_mode.Runnable)
            throw new ConfigurationException($"Invalid or not specified service mode. Set {SERVICE_MODE_CONFIGURATION_KEY} environmental variable");

        if (_mode.ServerEnabled)
        {
            _hostBuilder = WebApplication.CreateBuilder(args);
            _hostFactory = () => ((WebApplicationBuilder)_hostBuilder).Build();
        }
        else
        {
            _hostBuilder = Host.CreateApplicationBuilder(args);
            _hostFactory = () => ((HostApplicationBuilder)_hostBuilder).Build();
        }

        foreach (var configurationSource in configurationSources)
            _hostBuilder.Configuration.Add(configurationSource);

        var serviceInstance = _hostBuilder.Services.AddServiceInstance(options =>
        {
            options.Args = args;
        });

        _hostBuilder.AddAzureAppConfiguration()
            .AddAzureKeyVaultConfiguration()
            .AddLogger(optionsBuilder =>
            {
                optionsBuilder.ApplicationInsightsCredentials = _hostBuilder.Configuration.CreateAzureIdentityProvider().Default.Credentials;
                optionsBuilder.ServiceInstanceId = serviceInstance.Id;
            }, out var loggerResult);

        _registrationContext = new ServiceRegistrationContext(_mode, loggerResult.DiagnosticLogger);

        EnqueueBuiltInModulesIfCompatible(priorityModules: true);
    }

    public ServiceRunner WithModules(params IServiceRunnerModule[] modules)
    {
        EnqueueModulesIfCompatible(modules);
        return this;
    }

    public ServiceRunner WithModulesServiceRegistrations(params IServiceRunnerModuleHostConfiguration[] modules)
    {
        EnqueueModulesIfCompatible(modules);
        return this;
    }

    public ServiceRunner WithModulesHostConfigurations(params IServiceRunnerModuleServiceRegistration[] modules)
    {
        EnqueueModulesIfCompatible(modules);
        return this;
    }

    public async Task Run()
    {
        EnqueueBuiltInModulesIfCompatible(priorityModules: false);

        while (_serviceRegistrationOptionsBuilders.TryDequeue(out var optionsBuilder))
            optionsBuilder.ConfigureRegistrationOptionsBuilders(_registrationContext, _hostBuilder.Configuration);

        while (_serviceRegistrations.TryDequeue(out var serviceRegistration))
            serviceRegistration.RegisterServices(_hostBuilder.Services, _hostBuilder.Configuration, _registrationContext);

        var host = _hostFactory();

        while (_hostConfigurations.TryDequeue(out var hostConfiguration))
            await hostConfiguration.ConfigureHost(host, _registrationContext);

        await host.RunAsync();
    }

    private void EnqueueModulesIfCompatible(params IServiceRunnerModuleCompatibility[] modules)
    {
        foreach (var module in modules)
        {
            if (!module.IsCompatibleWith(_mode)) continue;

            if (module is IServiceRunnerModuleServiceRegistration serviceRegistration)
                _serviceRegistrations.Enqueue(serviceRegistration);
            if (module is IServiceRunnerModuleRegistrationOptionsBuilders optionsBuilder)
                _serviceRegistrationOptionsBuilders.Enqueue(optionsBuilder);
            if (module is IServiceRunnerModuleHostConfiguration hostConfiguration)
                _hostConfigurations.Enqueue(hostConfiguration);
        }
    }

    private void EnqueueBuiltInModulesIfCompatible(bool priorityModules)
    {
        if (priorityModules)
        {
            EnqueueModulesIfCompatible(new KernelServerModule());
            EnqueueModulesIfCompatible(new KernelWorkerModule());
        }
        else
        {
            EnqueueModulesIfCompatible(new ComponentsModule());
            EnqueueModulesIfCompatible(new KernelModule());
        }
    }
}