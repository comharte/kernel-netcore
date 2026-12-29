namespace Comharte.Kernel.Tests.Unit.Hosting.Endpoints.Security.Authorization.Policies;

public class RolePolicyTests
{
    [Fact]
    public void PolicyName_SingleRole_IncludesTypeNameAndRole()
    {
        var policy = new RolePolicy("Admin");

        Assert.Equal($"{typeof(RolePolicy).FullName}:Admin", policy.PolicyName);
    }

    [Fact]
    public void PolicyName_MultipleRoles_JoinsWithComma()
    {
        var policy = new RolePolicy("Admin", "User");

        Assert.Equal($"{typeof(RolePolicy).FullName}:Admin,User", policy.PolicyName);
    }

    [Fact]
    public void Equals_SameRoles_IsTrue()
    {
        var a = new RolePolicy("Admin", "User");
        var b = new RolePolicy("Admin", "User");

        Assert.Equal(a, b);
    }

    [Fact]
    public void Equals_DifferentRoles_IsFalse()
    {
        var a = new RolePolicy("Admin");
        var b = new RolePolicy("User");

        Assert.NotEqual(a, b);
    }

    [Fact]
    public void GetHashCode_SameRoles_AreEqual()
    {
        var a = new RolePolicy("Admin");
        var b = new RolePolicy("Admin");

        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void Build_AddsAuthenticatedUserAndRoleRequirements()
    {
        var builder = new AuthorizationPolicyBuilder("scheme");
        new RolePolicy("Admin").Build(builder);
        var policy = builder.Build();

        Assert.Equal(2, policy.Requirements.Count);
    }

    [Fact]
    public void Build_AttachesSchemes()
    {
        var builder = new AuthorizationPolicyBuilder("Bearer", "ApiKey");
        new RolePolicy("Admin").Build(builder);
        var policy = builder.Build();

        Assert.Contains("Bearer", policy.AuthenticationSchemes);
        Assert.Contains("ApiKey", policy.AuthenticationSchemes);
    }
}
