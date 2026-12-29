namespace Comharte.Kernel.Components.Tests.Unit.Agents.Identity;

public class ClaimsExtensionsTests
{
    [Fact]
    public void SearchClaims_MatchingType_ReturnsConvertedValues()
    {
        var claims = new[]
        {
            new Claim(IdentityClaimTypes.ROLE, "admin"),
            new Claim(IdentityClaimTypes.ROLE, "viewer"),
        };

        var result = claims.SearchClaims<string>(IdentityClaimTypes.ROLE);

        Assert.Equal(2, result.Count);
        Assert.Contains("admin", result);
        Assert.Contains("viewer", result);
    }

    [Fact]
    public void SearchClaims_NoMatchingType_ReturnsEmptyList()
    {
        var claims = new[] { new Claim(IdentityClaimTypes.EMAIL, "a@b.com") };

        var result = claims.SearchClaims<string>(IdentityClaimTypes.ROLE);

        Assert.Empty(result);
    }

    [Fact]
    public void SearchClaims_CaseInsensitiveTypeMatch()
    {
        var claims = new[] { new Claim(IdentityClaimTypes.ROLE.ToUpperInvariant(), "admin") };

        var result = claims.SearchClaims<string>(IdentityClaimTypes.ROLE.ToLowerInvariant());

        Assert.Single(result);
        Assert.Equal("admin", result[0]);
    }

    [Fact]
    public void SearchClaims_MultipleClaimTypes_ReturnsMatchesForAll()
    {
        var claims = new[]
        {
            new Claim(IdentityClaimTypes.ROLE, "admin"),
            new Claim(IdentityClaimTypes.PERMISSION, "read"),
        };

        var result = claims.SearchClaims<string>(IdentityClaimTypes.ROLE, IdentityClaimTypes.PERMISSION);

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void SearchClaims_GuidConversion_ReturnsGuid()
    {
        var id = Guid.NewGuid();
        var claims = new[] { new Claim(IdentityClaimTypes.GLOBAL_ID, id.ToString()) };

        var result = claims.SearchClaims<Guid>(IdentityClaimTypes.GLOBAL_ID);

        Assert.Single(result);
        Assert.Equal(id, result[0]);
    }

    [Fact]
    public void SearchClaims_InvalidValueForTargetType_IsSkipped()
    {
        var claims = new[]
        {
            new Claim(IdentityClaimTypes.GLOBAL_ID, "not-a-guid"),
            new Claim(IdentityClaimTypes.GLOBAL_ID, Guid.NewGuid().ToString()),
        };

        var result = claims.SearchClaims<Guid>(IdentityClaimTypes.GLOBAL_ID);

        Assert.Single(result);
    }

    [Fact]
    public void SearchClaims_UnsupportedTargetType_ReturnsEmptyList()
    {
        var claims = new[] { new Claim(IdentityClaimTypes.ROLE, "1.5") };

        var result = claims.SearchClaims<decimal>(IdentityClaimTypes.ROLE);

        Assert.Empty(result);
    }

    [Fact]
    public void SearchClaims_EmptyClaimsCollection_ReturnsEmptyList()
    {
        var result = Array.Empty<Claim>().SearchClaims<string>(IdentityClaimTypes.ROLE);
        Assert.Empty(result);
    }
}
