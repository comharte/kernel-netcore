namespace Comharte.Kernel.Tests.Unit.Hosting.Endpoints.Security.Authorization;

public class AuthorizationOptionsPolicyExtensionsTests
{
    private static readonly string[] Schemes = ["Bearer", "ApiKey"];

    [Fact]
    public void AddDefaultPolicy_SetsDefaultPolicy_WithSchemes()
    {
        var options = new AuthorizationOptions();

        options.AddDefaultPolicy(Schemes);

        Assert.NotNull(options.DefaultPolicy);
        Assert.Contains("Bearer", options.DefaultPolicy!.AuthenticationSchemes);
        Assert.Contains("ApiKey", options.DefaultPolicy.AuthenticationSchemes);
    }

    [Fact]
    public void AddFallbackPolicy_SetsFallbackPolicy_WithSchemes()
    {
        var options = new AuthorizationOptions();

        options.AddFallbackPolicy(Schemes);

        Assert.NotNull(options.FallbackPolicy);
        Assert.Contains("Bearer", options.FallbackPolicy!.AuthenticationSchemes);
    }

    [Fact]
    public void AddAnonymousPolicy_RegistersPolicyByName_WithSchemes()
    {
        var options = new AuthorizationOptions();

        options.AddAnonymousPolicy(Schemes);

        var policy = options.GetPolicy(AnonymousPolicy.NAME);
        Assert.NotNull(policy);
        Assert.Contains("Bearer", policy!.AuthenticationSchemes);
    }

    [Fact]
    public void AddBasicAuthenticationPolicy_RegistersPolicyByName_WithSchemes()
    {
        var options = new AuthorizationOptions();

        options.AddBasicAuthenticationPolicy(Schemes);

        var policy = options.GetPolicy(BasicAuthenticationPolicy.NAME);
        Assert.NotNull(policy);
        Assert.Contains("Bearer", policy!.AuthenticationSchemes);
    }

    [Fact]
    public void AddBasicRoleAuthorizationPolicy_RegistersPolicyWithBasicRolePolicyName()
    {
        var options = new AuthorizationOptions();

        options.AddBasicRoleAuthorizationPolicy(Schemes);

        var policy = options.GetPolicy(BasicRolePolicy.NAME);
        Assert.NotNull(policy);
        Assert.Contains("Bearer", policy!.AuthenticationSchemes);
    }

    [Fact]
    public void AddPolicy_WithBuilderDefinitions_RegistersPolicyByNameWithSchemes()
    {
        var options = new AuthorizationOptions();
        var definition = new RolePolicy("Admin");

        options.AddPolicy(Schemes, (IEnumerable<IAuthorizationPolicyDefinitionWithBuilder>)[definition]);

        var policy = options.GetPolicy(definition.PolicyName);
        Assert.NotNull(policy);
        Assert.Contains("Bearer", policy!.AuthenticationSchemes);
    }

    [Fact]
    public void AddPolicy_WithContextDefinitions_RegistersPolicyByNameWithSchemes()
    {
        var options = new AuthorizationOptions();
        var definition = new StubContextPolicy("ContextPolicy");

        options.AddPolicy(Schemes, (IEnumerable<IAuthorizationPolicyDefinitionWithContext>)[definition]);

        var policy = options.GetPolicy("ContextPolicy");
        Assert.NotNull(policy);
        Assert.Contains("Bearer", policy!.AuthenticationSchemes);
    }

    private sealed class StubContextPolicy(string name) : IAuthorizationPolicyDefinitionWithContext
    {
        public string PolicyName => name;
        public bool Authorize(AuthorizationHandlerContext context) => true;
    }
}
