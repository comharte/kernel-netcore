namespace Comharte.Kernel.Tests.Unit.Hosting.Endpoints.Security.Authorization.Policies;

public class AuthorizationPolicyCollectionTests
{
    [Fact]
    public void AddPolicy_WithBuilderDefinition_AddedToCollection()
    {
        var collection = new AuthorizationPolicyCollection();
        var policy = new RolePolicy("Admin");

        collection.AddPolicy(policy);

        Assert.Contains(policy, collection.PoliciesWithBuilder);
    }

    [Fact]
    public void AddPolicy_WithContextDefinition_AddedToCollection()
    {
        var collection = new AuthorizationPolicyCollection();
        var policy = new StubContextPolicy("MyPolicy");

        collection.AddPolicy(policy);

        Assert.Contains(policy, collection.PoliciesWithContext);
    }

    [Fact]
    public void AddPolicy_WithBuilderDelegate_RegisteredByName()
    {
        var collection = new AuthorizationPolicyCollection();

        collection.AddPolicy("DelegatePolicy", b => b.RequireAuthenticatedUser());

        Assert.Single(collection.PoliciesWithBuilder, p => p.PolicyName == "DelegatePolicy");
    }

    [Fact]
    public void AddPolicy_WithContextDelegate_RegisteredByName()
    {
        var collection = new AuthorizationPolicyCollection();

        collection.AddPolicy("ContextPolicy", _ => true);

        Assert.Single(collection.PoliciesWithContext, p => p.PolicyName == "ContextPolicy");
    }

    [Fact]
    public void AddPolicy_DuplicateBuilderDefinition_NotAddedTwice()
    {
        var collection = new AuthorizationPolicyCollection();
        var policy = new RolePolicy("Admin");

        collection.AddPolicy(policy);
        collection.AddPolicy(policy);

        Assert.Single(collection.PoliciesWithBuilder);
    }

    private sealed class StubContextPolicy(string name) : IAuthorizationPolicyDefinitionWithContext
    {
        public string PolicyName => name;
        public bool Authorize(AuthorizationHandlerContext context) => true;
    }
}
