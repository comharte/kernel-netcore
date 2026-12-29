namespace Comharte.Kernel.Hosting.Endpoints.System;

internal sealed class VersionEndpoint(EndpointConfiguration config) : IEndpoint
{
    public IEndpointRouteBuilder Register(IEndpointRouteBuilder builder, bool internalRoutingEnabled)
    {
        var assembly = Assembly.GetEntryAssembly();
        var name = assembly?.GetName().Name ?? "unknown";
        var version = assembly?.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
            ?? "unknown";

        var policy = config.SystemEndpoints.AllowAnonymous ? AnonymousPolicy.NAME : BasicAuthenticationPolicy.NAME;

        builder.MapGet(HttpRoutings.GetSystemRoute("version"), () =>
            Results.Ok(new { name, version }))
            .RequireAuthorization(policy);

        return builder;
    }
}
