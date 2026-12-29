namespace Comharte.Kernel.Tests.Unit.Hosting.Endpoints.Security;

public class SecurityConstantsTests
{
    [Fact]
    public void WellKnownClaimTypes_GlobalId_ContainsExpectedAliases()
    {
        Assert.Contains("globalId", SecurityConstants.WellKnownClaimTypes.GlobalId);
        Assert.Contains("global_id", SecurityConstants.WellKnownClaimTypes.GlobalId);
        Assert.Contains("sub", SecurityConstants.WellKnownClaimTypes.GlobalId);
        Assert.Contains("oid", SecurityConstants.WellKnownClaimTypes.GlobalId);
    }

    [Fact]
    public void WellKnownClaimTypes_Email_ContainsExpectedAliases()
    {
        Assert.Contains("email", SecurityConstants.WellKnownClaimTypes.Email);
        Assert.Contains("emails", SecurityConstants.WellKnownClaimTypes.Email);
    }

    [Fact]
    public void WellKnownRoles_HasExpectedValues()
    {
        Assert.Equal("Basic", SecurityConstants.WellKnownRoles.BASIC);
        Assert.Equal("Read.All", SecurityConstants.WellKnownRoles.READ_ALL);
        Assert.Equal("Write.All", SecurityConstants.WellKnownRoles.WRITE_ALL);
        Assert.Equal("TrustedService", SecurityConstants.WellKnownRoles.TRUSTED_SERVICE);
    }
}
