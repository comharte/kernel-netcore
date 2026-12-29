using IdentityModel = Comharte.Kernel.Components.Identity.Identity;

namespace Comharte.Kernel.Components.Tests.Unit.Agents.Identity;

public class IdentityTests
{
    private static ClaimsPrincipal BuildPrincipal(Guid globalId, IdentityType identityType, IEnumerable<Claim>? extra = null)
    {
        var claims = new List<Claim>
        {
            new(IdentityClaimTypes.GLOBAL_ID, globalId.ToString()),
            new(IdentityClaimTypes.IDENTITY_TYPE, identityType.ToString()),
        };

        if (extra is not null)
            claims.AddRange(extra);

        return new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
    }

    [Fact]
    public void ANONYMOUS_IsNotAuthenticated()
    {
        Assert.False(IdentityModel.ANONYMOUS.IsAuthenticated);
    }

    [Fact]
    public void ANONYMOUS_HasZeroGuid()
    {
        Assert.Equal(Guid.Parse("00000000-0000-0000-0000-00000000000A"), IdentityModel.ANONYMOUS.GlobalId);
    }

    [Fact]
    public void ANONYMOUS_HasAnonymousType()
    {
        Assert.Equal(IdentityType.ANONYMOUS, IdentityModel.ANONYMOUS.IdentityType);
    }

    [Fact]
    public void SYSTEM_IsAuthenticated()
    {
        Assert.True(IdentityModel.SYSTEM.IsAuthenticated);
    }

    [Fact]
    public void SYSTEM_HasSystemType()
    {
        Assert.Equal(IdentityType.SYSTEM, IdentityModel.SYSTEM.IdentityType);
    }

    [Fact]
    public void SYSTEM_HasKnownGuid()
    {
        Assert.Equal(Guid.Parse("11111111-1111-1111-1111-111111111111"), IdentityModel.SYSTEM.GlobalId);
    }

    [Fact]
    public void Constructor_ValidPrincipal_SetsGlobalId()
    {
        var id = Guid.NewGuid();
        var principal = BuildPrincipal(id, IdentityType.USER);
        var identity = new IdentityModel(principal);
        Assert.Equal(id, identity.GlobalId);
    }

    [Fact]
    public void Constructor_ValidPrincipal_SetsIdentityType()
    {
        var principal = BuildPrincipal(Guid.NewGuid(), IdentityType.SERVICE);
        var identity = new IdentityModel(principal);
        Assert.Equal(IdentityType.SERVICE, identity.IdentityType);
    }

    [Fact]
    public void Constructor_UserType_IsAuthenticated()
    {
        var principal = BuildPrincipal(Guid.NewGuid(), IdentityType.USER);
        var identity = new IdentityModel(principal);
        Assert.True(identity.IsAuthenticated);
    }

    [Fact]
    public void Constructor_AnonymousType_IsNotAuthenticated()
    {
        var principal = BuildPrincipal(Guid.Empty, IdentityType.ANONYMOUS);
        var identity = new IdentityModel(principal);
        Assert.False(identity.IsAuthenticated);
    }

    [Fact]
    public void Constructor_ExtraClaims_ExposedViaDictionary()
    {
        var principal = BuildPrincipal(Guid.NewGuid(), IdentityType.USER,
        [
            new Claim(IdentityClaimTypes.EMAIL, "user@example.com")
        ]);
        var identity = new IdentityModel(principal);
        Assert.True(identity.ContainsKey(IdentityClaimTypes.EMAIL));
        Assert.Equal("user@example.com", identity[IdentityClaimTypes.EMAIL].ToString());
    }

    [Fact]
    public void Constructor_MultipleValuesForSameClaimType_AreGrouped()
    {
        var principal = BuildPrincipal(Guid.NewGuid(), IdentityType.USER,
        [
            new Claim(IdentityClaimTypes.ROLE, "admin"),
            new Claim(IdentityClaimTypes.ROLE, "viewer"),
        ]);
        var identity = new IdentityModel(principal);
        var roles = identity[IdentityClaimTypes.ROLE];
        Assert.Contains("admin", roles.ToArray());
        Assert.Contains("viewer", roles.ToArray());
    }

    [Fact]
    public void Constructor_MissingGlobalIdClaim_ThrowsIdentityException()
    {
        var claims = new[] { new Claim(IdentityClaimTypes.IDENTITY_TYPE, IdentityType.USER.ToString()) };
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
        Assert.Throws<IdentityException>(() => new IdentityModel(principal));
    }

    [Fact]
    public void Constructor_MissingIdentityTypeClaim_ThrowsIdentityException()
    {
        var claims = new[] { new Claim(IdentityClaimTypes.GLOBAL_ID, Guid.NewGuid().ToString()) };
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
        Assert.Throws<IdentityException>(() => new IdentityModel(principal));
    }

    [Fact]
    public void Constructor_InvalidIdentityTypeValue_ThrowsIdentityException()
    {
        var claims = new[]
        {
            new Claim(IdentityClaimTypes.GLOBAL_ID, Guid.NewGuid().ToString()),
            new Claim(IdentityClaimTypes.IDENTITY_TYPE, "INVALID"),
        };
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
        Assert.Throws<IdentityException>(() => new IdentityModel(principal));
    }

    [Fact]
    public void Constructor_DuplicateGlobalIdClaim_ThrowsIdentityException()
    {
        var id = Guid.NewGuid();
        var claims = new[]
        {
            new Claim(IdentityClaimTypes.GLOBAL_ID, id.ToString()),
            new Claim(IdentityClaimTypes.GLOBAL_ID, Guid.NewGuid().ToString()),
            new Claim(IdentityClaimTypes.IDENTITY_TYPE, IdentityType.USER.ToString()),
        };
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
        Assert.Throws<IdentityException>(() => new IdentityModel(principal));
    }

    [Fact]
    public void Count_ReflectsDistinctClaimTypes()
    {
        var principal = BuildPrincipal(Guid.NewGuid(), IdentityType.USER,
        [
            new Claim(IdentityClaimTypes.EMAIL, "a@b.com")
        ]);
        var identity = new IdentityModel(principal);
        Assert.Equal(3, identity.Count); // GLOBAL_ID, IDENTITY_TYPE, EMAIL
    }

    [Fact]
    public void TryGetValue_ReturnsTrue_WhenClaimExists()
    {
        var principal = BuildPrincipal(Guid.NewGuid(), IdentityType.USER);
        var identity = new IdentityModel(principal);
        Assert.True(identity.TryGetValue(IdentityClaimTypes.GLOBAL_ID, out _));
    }

    [Fact]
    public void TryGetValue_ReturnsFalse_WhenClaimAbsent()
    {
        var principal = BuildPrincipal(Guid.NewGuid(), IdentityType.USER);
        var identity = new IdentityModel(principal);
        Assert.False(identity.TryGetValue(IdentityClaimTypes.EMAIL, out _));
    }
}
