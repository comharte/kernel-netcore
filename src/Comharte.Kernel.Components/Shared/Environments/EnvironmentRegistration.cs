namespace Comharte.Kernel.Components.Shared.Environments;

public static class EnvironmentRegistration
{
    public class Options
    {
        public Options(Action<Options>? configure)
        {
            configure?.Invoke(this);
        }

        public string? OverrideServiceName { get; set; }

        public string[] Args { get; set; } = [];
    }

    public static IServiceInstance AddServiceInstance(this IServiceCollection services, Action<Options>? configure = null)
    {
        var serviceInstance = new ServiceInstance(Guid.NewGuid(), GetServiceName(new Options(configure)));
        services.AddSingleton<IServiceInstance>(serviceInstance);
        return serviceInstance;
    }

    private static string GetServiceName(Options options)
    {
        if (!string.IsNullOrWhiteSpace(options.OverrideServiceName))
        {
            return options.OverrideServiceName;
        }

        var argServiceName = options.Args.FirstOrDefault(arg => arg.StartsWith("--service-name="))?.Split('=')[1];

        if (!string.IsNullOrWhiteSpace(argServiceName))
        {
            return argServiceName;
        }

        var envServiceName = Environment.GetEnvironmentVariable("SERVICE_NAME");

        if (!string.IsNullOrWhiteSpace(envServiceName))
        {
            return envServiceName;
        }

        var entryAssemblyName = Assembly.GetEntryAssembly()?.GetName().Name;

        if (!string.IsNullOrWhiteSpace(entryAssemblyName))
        {
            return entryAssemblyName;
        }

        return "UNKNOWN";
    }
}