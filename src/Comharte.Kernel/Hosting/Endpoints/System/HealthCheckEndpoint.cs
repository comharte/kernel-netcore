namespace Comharte.Kernel.Hosting.Endpoints.System;

internal sealed class HealthCheckEndpoint(EndpointConfiguration config) : IEndpoint
{
    public IEndpointRouteBuilder Register(IEndpointRouteBuilder builder, bool internalRoutingEnabled)
    {
        var policy = config.SystemEndpoints.AllowAnonymous ? AnonymousPolicy.NAME : BasicAuthenticationPolicy.NAME;

        builder.MapHealthChecks(HttpRoutings.GetSystemRoute("health"))
            .RequireAuthorization(policy);

        builder.MapHealthChecks("/healthz")
            .RequireAuthorization(policy);

        return builder;
    }
}
