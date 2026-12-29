namespace Comharte.Kernel.Hosting.Endpoints.System;

internal sealed class PingEndpoint : IEndpoint
{
    public IEndpointRouteBuilder Register(IEndpointRouteBuilder builder, bool internalRoutingEnabled)
    {
        builder.MapGet(HttpRoutings.GetSystemRoute("ping"), (ITimeService time) =>
            Results.Text(time.SystemDate().Ticks.ToString()))
            .RequireAuthorization(AnonymousPolicy.NAME);

        return builder;
    }
}
