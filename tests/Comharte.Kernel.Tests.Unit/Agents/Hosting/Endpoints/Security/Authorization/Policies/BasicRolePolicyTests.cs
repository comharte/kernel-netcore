namespace Comharte.Kernel.Tests.Unit.Hosting.Endpoints.Security.Authorization.Policies;

public class BasicRolePolicyTests
{
    [Fact]
    public void NAME_StartsWithRolePolicyTypeName()
    {
        Assert.StartsWith(typeof(RolePolicy).FullName!, BasicRolePolicy.NAME);
    }

    [Fact]
    public void NAME_ContainsBasicRole()
    {
        Assert.Contains(SecurityConstants.WellKnownRoles.BASIC, BasicRolePolicy.NAME);
    }

    [Fact]
    public void NAME_ContainsTrustedServiceRole()
    {
        Assert.Contains(SecurityConstants.WellKnownRoles.TRUSTED_SERVICE, BasicRolePolicy.NAME);
    }

    [Fact]
    public void CreateAssertation_ReturnsPolicyWithNameMatchingNAME()
    {
        var assertion = BasicRolePolicy.CreateAssertation();

        Assert.Equal(BasicRolePolicy.NAME, assertion.PolicyName);
    }
}
