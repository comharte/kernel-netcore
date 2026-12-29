namespace Comharte.Kernel.Hosting.Endpoints;

public interface IEndpointAuthorizationBuilder
{
    void AddAuthorization(IEndpointConventionBuilder routeHandlerBuilder);
}

public class EndpointAuthorizationAllowAnonymous : IEndpointAuthorizationBuilder
{
    public void AddAuthorization(IEndpointConventionBuilder routeHandlerBuilder)
    {
        routeHandlerBuilder.AllowAnonymous();
    }
}

public class EndpointAuthorizationRequireAuthenticatedUser : IEndpointAuthorizationBuilder
{
    public void AddAuthorization(IEndpointConventionBuilder routeHandlerBuilder)
    {
        routeHandlerBuilder.RequireAuthorization(cfg =>
        {
            cfg.RequireAuthenticatedUser();
        });
    }
}

public class EndpointAuthorizationRequireRoles : IEndpointAuthorizationBuilder
{
    private readonly string[] _roles;

    public EndpointAuthorizationRequireRoles(string[] roles)
    {
        _roles = roles;
    }

    public void AddAuthorization(IEndpointConventionBuilder routeHandlerBuilder)
    {
        routeHandlerBuilder.RequireAuthorization(cfg =>
        {
            cfg.RequireRole(_roles);
        });
    }
}

public class EndpointAuthorizationRequirePolicies : IEndpointAuthorizationBuilder
{
    private readonly string[] _policies;

    public EndpointAuthorizationRequirePolicies(string[] policies)
    {
        _policies = policies;
    }

    public void AddAuthorization(IEndpointConventionBuilder routeHandlerBuilder)
    {
        routeHandlerBuilder.RequireAuthorization(_policies);
    }
}

public class EndpointAuthorizationRequirePolicy : IEndpointAuthorizationBuilder
{
    private readonly AuthorizationPolicy _policy;

    public EndpointAuthorizationRequirePolicy(AuthorizationPolicy policy)
    {
        _policy = policy;
    }

    public void AddAuthorization(IEndpointConventionBuilder routeHandlerBuilder)
    {
        routeHandlerBuilder.RequireAuthorization(_policy);
    }
}