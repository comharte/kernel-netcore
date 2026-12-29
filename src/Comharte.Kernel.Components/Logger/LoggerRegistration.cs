using static Comharte.Kernel.Components.Logger.LoggerConfiguration;

namespace Comharte.Kernel.Components.Logger;

public static class LoggerRegistration
{
    private sealed class RegistrationMarker;

    public class Options
    {
        public Options(Action<Options>? builder)
        {
            ApplicationInsightsCredentials = null;
            builder?.Invoke(this);
        }

        public string? ServiceInstanceId { get; set; }

        public TokenCredential? ApplicationInsightsCredentials { get; set; }
    }

    public class Result
    {
        public ILogger DiagnosticLogger { get; init; } = null!;
    }

    public static IHostApplicationBuilder AddLogger(this IHostApplicationBuilder hostBuilder, Action<Options>? optionsBuilder, out Result result)
    {
        hostBuilder.Services.AddLogger(hostBuilder.Configuration, optionsBuilder, out result);
        return hostBuilder;
    }

    public static IServiceCollection AddLogger(this IServiceCollection services, IConfiguration appConfiguration, Action<Options>? optionsBuilder, out Result result)
    {
        services.EnsureSingleRegistration<RegistrationMarker>();

        var options = new Options(optionsBuilder);

        var loggerConfiguration = appConfiguration.TryGetSectionValue<LoggerConfiguration>(out var configuration)
            ? Configure(configuration, options, new LoggerLevelController(configuration.MinimumLevel.Global))
            : Configure();

        SelfLog.Enable(Console.Error.WriteLine);
        Log.Logger = loggerConfiguration.CreateLogger();

        services.AddSerilog();

        result = new Result()
        {
            DiagnosticLogger = new LoggerFactory()
                .AddSerilog(Log.Logger)
                .CreateLogger(nameof(Result.DiagnosticLogger))
        };

        return services;
    }

    private static SerilogLoggerConfiguration Configure()
        => new SerilogLoggerConfiguration()
                    .WriteTo.Console();

    private static SerilogLoggerConfiguration Configure(LoggerConfiguration configuration, Options options, LoggerLevelController logLevelController)
        => new SerilogLoggerConfiguration()
            .ConfigureMinimumLevel(configuration.MinimumLevel)
            .ConfigureEnrich(configuration.Enrich, options)
            .WriteToConsole(configuration.Sinks.Console, logLevelController)
            .WriteToApplicationInsights(configuration.Sinks.ApplicationInsights, options, logLevelController)
            .WriteToDatadog(configuration.Sinks.Datadog, logLevelController);

    private static SerilogLoggerConfiguration ConfigureMinimumLevel(this SerilogLoggerConfiguration serilogConfiguration, LoggerConfigurationMinimumLevel minimumLevelConfiguration)
    {
        serilogConfiguration.MinimumLevel.Is(minimumLevelConfiguration.Global);

        foreach (var overrideConfiguration in minimumLevelConfiguration.Override)
        {
            serilogConfiguration.MinimumLevel.Override(overrideConfiguration.Key.Replace('-', '.'), overrideConfiguration.Value);
        }

        return serilogConfiguration;
    }

    private static SerilogLoggerConfiguration ConfigureEnrich(this SerilogLoggerConfiguration serilogConfiguration, LoggerConfigurationEnrich enrichConfiguration, Options options)
    {
        serilogConfiguration.Enrich.WithExceptionDetails();
        serilogConfiguration.Enrich.FromLogContext();

        foreach (var property in enrichConfiguration.Properties)
        {
            serilogConfiguration.Enrich.WithProperty(property.Key, property.Value);
        }

        if (!string.IsNullOrWhiteSpace(options.ServiceInstanceId))
        {
            serilogConfiguration.Enrich.WithProperty(nameof(options.ServiceInstanceId), options.ServiceInstanceId);
        }

        return serilogConfiguration;
    }

    private static SerilogLoggerConfiguration WriteToConsole(this SerilogLoggerConfiguration serilogConfiguration, LoggerConfigurationSinkConsole sinkConfiguration, LoggerLevelController logLevelController)
    {
        if (sinkConfiguration.Enabled)
        {
            var levelSwitch = logLevelController.ConfigureSwitch(nameof(WriteToConsole), sinkConfiguration.MinimumLevel);
            serilogConfiguration.WriteTo.Console(levelSwitch: levelSwitch);
        }

        return serilogConfiguration;
    }

    private static SerilogLoggerConfiguration WriteToApplicationInsights(this SerilogLoggerConfiguration serilogConfiguration, LoggerConfigurationSinkApplicationInsights sinkConfiguration, Options options, LoggerLevelController logLevelController)
    {
        if (sinkConfiguration.Enabled)
        {
            if (string.IsNullOrEmpty(sinkConfiguration.InstrumentationKey))
            {
                throw new ConfigurationException("InstrumentationKey is required for Application Insights sink.");
            }

            if (options.ApplicationInsightsCredentials == null)
            {
                throw new ConfigurationException("ApplicationInsightsCredentials is required for Application Insights sink.");
            }

            var telemetryConverter = TelemetryConverter.Traces;
            var configuration = TelemetryConfiguration.CreateDefault();
            configuration.ConnectionString = $"InstrumentationKey={sinkConfiguration.InstrumentationKey}";
            configuration.SetAzureTokenCredential(options.ApplicationInsightsCredentials);

            var levelSwitch = logLevelController.ConfigureSwitch(nameof(WriteToApplicationInsights), sinkConfiguration.MinimumLevel);
            serilogConfiguration.WriteTo.ApplicationInsights(configuration, telemetryConverter, levelSwitch: levelSwitch);
        }

        return serilogConfiguration;
    }

    private static SerilogLoggerConfiguration WriteToDatadog(this SerilogLoggerConfiguration serilogConfiguration, LoggerConfigurationSinkDatadog sinkConfiguration, LoggerLevelController logLevelController)
    {
        if (sinkConfiguration.Enabled)
        {
            if (string.IsNullOrEmpty(sinkConfiguration.ApiKey))
            {
                throw new ConfigurationException("ApiKey is required for Datadog sink.");
            }

            var datadogConfiguration = string.IsNullOrEmpty(sinkConfiguration.Url)
                ? new DatadogConfiguration()
                : new DatadogConfiguration(url: sinkConfiguration.Url);

            serilogConfiguration.WriteTo.DatadogLogs(
                sinkConfiguration.ApiKey,
                configuration: datadogConfiguration,
                restrictedToMinimumLevel: sinkConfiguration.MinimumLevel ?? logLevelController.GetCurrentLevels()["Global"]);
        }

        return serilogConfiguration;
    }
}