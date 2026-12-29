namespace Comharte.Kernel.Hosting.Endpoints.Security.Authorization;

internal static class AuthorizationOptionsPolicyExtensions
{
    public static AuthorizationOptions AddDefaultPolicy(this AuthorizationOptions options, IEnumerable<string> schemes)
    {
        options.DefaultPolicy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .AddAuthenticationSchemes([.. schemes])
            .Build();
        return options;
    }

    public static AuthorizationOptions AddFallbackPolicy(this AuthorizationOptions options, IEnumerable<string> schemes)
    {
        options.FallbackPolicy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .AddAuthenticationSchemes([.. schemes])
            .Build();
        return options;
    }

    internal static AuthorizationOptions AddAnonymousPolicy(this AuthorizationOptions options, IEnumerable<string> schemes)
    {
        options.AddPolicy(AnonymousPolicy.NAME, b => b
            .AddAuthenticationSchemes([.. schemes])
            .RequireAssertion(_ => true));
        return options;
    }

    internal static AuthorizationOptions AddBasicAuthenticationPolicy(this AuthorizationOptions options, IEnumerable<string> schemes)
    {
        options.AddPolicy(BasicAuthenticationPolicy.NAME, b => b
            .RequireAuthenticatedUser()
            .AddAuthenticationSchemes([.. schemes]));
        return options;
    }

    internal static AuthorizationOptions AddBasicRoleAuthorizationPolicy(this AuthorizationOptions options, IEnumerable<string> schemes)
        => options.AddPolicy(schemes, [BasicRolePolicy.CreateAssertation()]);

    public static AuthorizationOptions AddPolicy(this AuthorizationOptions options, IEnumerable<string> schemes, IEnumerable<IAuthorizationPolicyDefinitionWithBuilder> definitions)
    {
        foreach (var definition in definitions)
        {
            options.AddPolicy(definition.PolicyName, b =>
            {
                b.AddAuthenticationSchemes([.. schemes]);
                definition.Build(b);
            });
        }
        return options;
    }

    public static AuthorizationOptions AddPolicy(this AuthorizationOptions options, IEnumerable<string> schemes, IEnumerable<IAuthorizationPolicyDefinitionWithContext> definitions)
    {
        foreach (var definition in definitions)
        {
            options.AddPolicy(definition.PolicyName, b => b
                .RequireAuthenticatedUser()
                .AddAuthenticationSchemes([.. schemes])
                .RequireAssertion(definition.Authorize));
        }
        return options;
    }
}
