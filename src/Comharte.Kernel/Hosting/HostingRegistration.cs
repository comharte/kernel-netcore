using Comharte.Kernel.Hosting.Messaging.AzureServiceBus;

namespace Comharte.Kernel.Hosting;

public static class HostingRegistration
{
    public class Options
    {
        private readonly HashSet<Assembly> _hostingAssemblies = [];

        private readonly AuthorizationPolicyCollection _authorizationPolicies = new();

        public Options(Action<Options>? builder)
        {
            builder?.Invoke(this);
        }

        internal IReadOnlyCollection<Assembly> HostingAssemblies => _hostingAssemblies;

        public AuthorizationPolicyCollection AuthorizationPolicies => _authorizationPolicies;

        public void AddHostingAssembly(Assembly assembly)
            => _hostingAssemblies.Add(assembly);

        public void AddHostingAssembly<TAnyAssemblyType>()
            => AddHostingAssembly(typeof(TAnyAssemblyType).Assembly);
    }

    internal static IServiceCollection AddMessaging(this IServiceCollection services)
        => services.AddSingleton<IAzureServiceBusProcessorMessageHandler, AzureServiceBusProcessorMessageHandler>();
    

    internal static IServiceCollection AddWorkerServices(this IServiceCollection services, IServiceRegistrationOptions optionsConsumer)
    {
        var options = new Options(optionsConsumer.GetOptionsBuilder<Options>());

        foreach (var type in options.HostingAssemblies
            .SelectMany(a => a.GetTypes())
            .Where(t => t is { IsAbstract: false, IsInterface: false } && t.IsAssignableTo(typeof(WorkerService))))
        {
            services.AddSingleton(type);
            services.AddSingleton(typeof(IHostedService), sp => sp.GetRequiredService(type));
        }

        return services;
    }

    internal static WebApplication RegisterEndpoints(this WebApplication webApplication, IServiceRegistrationOptions optionsConsumer)
    {
        var endpointConfiguration = webApplication.Services.GetRequiredService<EndpointConfiguration>();

        webApplication.UseMiddleware<EndpointGatewayMiddleware>();
        webApplication.UseEndpointCors(endpointConfiguration);
        webApplication.UseEndpointMetadata(endpointConfiguration);
        webApplication.UseAuthentication();
        webApplication.UseAuthorization();

        var endpointsOptions = new EndpointsOptions(optionsConsumer.GetOptionsBuilder<EndpointsOptions>());

        foreach (var endpoint in webApplication.Services.GetServices<IEndpoint>()
            .Concat(webApplication.Services.GetServices<IEndpointGroup>().SelectMany(g => g))
            .Distinct())
        {
            endpoint.Register(webApplication, endpointsOptions.InternalRoutingEnabled);
        }

        return webApplication;
    }


    internal static IServiceCollection AddEndpoints(this IServiceCollection services, IConfiguration configuration, IServiceRegistrationOptions optionsConsumer)
    {
        var options = new Options(optionsConsumer.GetOptionsBuilder<Options>());
        var endpointConfiguration = configuration.GetSectionValueOrDefault(EndpointConfiguration.DEFAULT);

        services
            .AddSingleton(endpointConfiguration)
            .AddScoped<IEndpointApplicationContextBuilder, EndpointApplicationContextBuilder>()
            .AddAuthentication(endpointConfiguration, out var schemes)
            .AddAuthorization(schemes, options)
            .AddCors();

        services.AddHealthChecks();
        services.AddEndpointMetadata(endpointConfiguration);

        if (endpointConfiguration.SystemEndpoints.PingEnabled)
            services.AddSingleton<IEndpoint, PingEndpoint>();

        if (endpointConfiguration.SystemEndpoints.HealthCheckEnabled)
            services.AddSingleton<IEndpoint, HealthCheckEndpoint>();

        if (endpointConfiguration.SystemEndpoints.VersionEnabled)
            services.AddSingleton<IEndpoint, VersionEndpoint>();

        foreach (var type in options.HostingAssemblies
            .SelectMany(a => a.GetTypes())
            .Where(t => t is { IsAbstract: false, IsInterface: false }))
        {
            if (type.IsAssignableTo(typeof(IEndpointGroup)))
                services.AddSingleton(typeof(IEndpointGroup), type);

            if (type.IsAssignableTo(typeof(IEndpoint)))
                services.AddSingleton(typeof(IEndpoint), type);
        }

        return services;
    }

    private static IServiceCollection AddAuthentication(this IServiceCollection services, EndpointConfiguration configuration, out IEnumerable<string> schemes)
    {
        schemes = configuration.Authentication.Bearer.Keys;

        var authBuilder = services.AddAuthentication();

        if (!schemes.Any()) return services;

        foreach (var scheme in configuration.Authentication.Bearer)
        {
            authBuilder.AddJwtBearer(scheme.Key, options =>
            {
                options.Authority = scheme.Value.Authority;
                options.Audience = scheme.Value.Audience;
                options.MapInboundClaims = false;
            });
        }

        services.AddScoped<IClaimsTransformation, ClaimsTransformation>();

        return services;
    }

    private static IServiceCollection AddAuthorization(this IServiceCollection services, IEnumerable<string> schemes, Options options)
    {
        services.AddAuthorization(configure =>
        {
            configure.AddAnonymousPolicy(schemes);

            if (!schemes.Any()) return;

            configure
                .AddDefaultPolicy(schemes)
                .AddFallbackPolicy(schemes)
                .AddBasicAuthenticationPolicy(schemes)
                .AddBasicRoleAuthorizationPolicy(schemes)
                .AddPolicy(schemes, options.AuthorizationPolicies.PoliciesWithContext)
                .AddPolicy(schemes, options.AuthorizationPolicies.PoliciesWithBuilder);
        });

        return services;
    }

    private static IServiceCollection AddEndpointMetadata(this IServiceCollection services, EndpointConfiguration config)
    {
        if (!config.Metadata.IsEnabled) return services;

        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, context, cancellationToken) =>
            {
                var metadata = config.Metadata;

                document.Info.Title = metadata.Title;
                document.Info.Version = metadata.Version;

                if (!string.IsNullOrEmpty(metadata.Description))
                    document.Info.Description = metadata.Description;

                if (!string.IsNullOrEmpty(metadata.Contact.Name))
                    document.Info.Contact = new OpenApiContact
                    {
                        Name = metadata.Contact.Name,
                        Email = metadata.Contact.Email,
                        Url = !string.IsNullOrEmpty(metadata.Contact.Url) ? new Uri(metadata.Contact.Url) : null
                    };

                if (!string.IsNullOrEmpty(metadata.License.Name))
                    document.Info.License = new OpenApiLicense
                    {
                        Name = metadata.License.Name,
                        Url = !string.IsNullOrEmpty(metadata.License.Url) ? new Uri(metadata.License.Url) : null
                    };

                return Task.CompletedTask;
            });
        });

        return services;
    }

    private static WebApplication UseEndpointMetadata(this WebApplication app, EndpointConfiguration config)
    {
        if (config.Metadata.IsEnabled)
            app.MapOpenApi(HttpRoutings.GetSystemRoute("metadata"));

        return app;
    }

    private static WebApplication UseEndpointCors(this WebApplication app, EndpointConfiguration config)
    {
        var cors = config.Cors;

        if (!cors.IsEnabled) return app;

        if (!cors.AllowAnyOrigin && cors.AllowedOrigins.Count == 0)
        {
            throw new ConfigurationException("CORS is enabled but no origins are configured. Set AllowedOrigins or use \"*\".");
        }

        app.UseCors(builder =>
        {
            if (cors.AllowAnyOrigin)
                builder.AllowAnyOrigin();
            else if (cors.AllowedOrigins.Count > 0)
                builder.WithOrigins([.. cors.AllowedOrigins]);

            if (cors.AllowAnyMethod)
                builder.AllowAnyMethod();
            else if (cors.AllowedMethods.Count > 0)
                builder.WithMethods([.. cors.AllowedMethods]);

            if (cors.AllowAnyHeader)
                builder.AllowAnyHeader();
            else if (cors.AllowedHeaders.Count > 0)
                builder.WithHeaders([.. cors.AllowedHeaders]);

            if (cors.AllowCredentials)
                builder.AllowCredentials();
            else
                builder.DisallowCredentials();

            if (cors.ExposedHeaders.Count > 0)
                builder.WithExposedHeaders([.. cors.ExposedHeaders]);

            if (cors.PreflightMaxAge.HasValue)
                builder.SetPreflightMaxAge(TimeSpan.FromSeconds(cors.PreflightMaxAge.Value));
        });

        return app;
    }
}
