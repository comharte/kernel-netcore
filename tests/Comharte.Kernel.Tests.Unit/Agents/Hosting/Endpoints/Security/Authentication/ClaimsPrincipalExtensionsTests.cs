namespace Comharte.Kernel.Tests.Unit.Hosting.Endpoints.Security.Authentication;

public class ClaimsPrincipalExtensionsTests
{
    private static ClaimsPrincipal Principal(params Claim[] claims)
        => new(new ClaimsIdentity(claims));

    // ── SearchClaimValues ─────────────────────────────────────────────────

    [Fact]
    public void SearchClaimValues_ReturnsAllMatchingValues()
    {
        var principal = Principal(
            new Claim("role", "Admin"),
            new Claim("roles", "Editor"));

        var result = principal.SearchClaimValues<string>("role", "roles");

        Assert.Equal(2, result.Count);
        Assert.Contains("Admin", result);
        Assert.Contains("Editor", result);
    }

    [Fact]
    public void SearchClaimValues_ReturnsEmpty_WhenNoMatch()
    {
        var principal = Principal(new Claim("sub", "user1"));

        var result = principal.SearchClaimValues<string>("role");

        Assert.Empty(result);
    }

    // ── SingleClaimValue ──────────────────────────────────────────────────

    [Fact]
    public void SingleClaimValue_ReturnsSingleValue()
    {
        var principal = Principal(new Claim("sub", "user1"));

        var result = principal.SingleClaimValue<string>("sub");

        Assert.Equal("user1", result);
    }

    [Fact]
    public void SingleClaimValue_Throws_WhenNoClaimFound()
    {
        var principal = Principal();

        Assert.Throws<AccessDeniedException>(() => principal.SingleClaimValue<string>("sub"));
    }

    [Fact]
    public void SingleClaimValue_Throws_WhenMultipleClaimsFound()
    {
        var principal = Principal(
            new Claim("role", "Admin"),
            new Claim("role", "Editor"));

        Assert.Throws<AccessDeniedException>(() => principal.SingleClaimValue<string>("role"));
    }

    // ── FirstClaimValue ───────────────────────────────────────────────────

    [Fact]
    public void FirstClaimValue_ReturnsFirst_WhenMultiple()
    {
        var principal = Principal(
            new Claim("role", "Admin"),
            new Claim("role", "Editor"));

        var result = principal.FirstClaimValue<string>("role");

        Assert.Equal("Admin", result);
    }

    [Fact]
    public void FirstClaimValue_Throws_WhenNoClaimFound()
    {
        var principal = Principal();

        Assert.Throws<AccessDeniedException>(() => principal.FirstClaimValue<string>("sub"));
    }

    // ── SingleOrDefaultClaimValue ─────────────────────────────────────────

    [Fact]
    public void SingleOrDefaultClaimValue_ReturnsDefault_WhenNotFound()
    {
        var principal = Principal();

        var result = principal.SingleOrDefaultClaimValue<string>("sub");

        Assert.Null(result);
    }

    [Fact]
    public void SingleOrDefaultClaimValue_Throws_WhenMultipleFound()
    {
        var principal = Principal(
            new Claim("role", "Admin"),
            new Claim("role", "Editor"));

        Assert.Throws<AccessDeniedException>(() => principal.SingleOrDefaultClaimValue<string>("role"));
    }

    // ── FirstOrDefaultClaimValue ──────────────────────────────────────────

    [Fact]
    public void FirstOrDefaultClaimValue_ReturnsDefault_WhenNotFound()
    {
        var principal = Principal();

        var result = principal.FirstOrDefaultClaimValue<string>("sub");

        Assert.Null(result);
    }

    [Fact]
    public void FirstOrDefaultClaimValue_ReturnsFirst_WhenMultiple()
    {
        var principal = Principal(
            new Claim("role", "Admin"),
            new Claim("role", "Editor"));

        var result = principal.FirstOrDefaultClaimValue<string>("role");

        Assert.Equal("Admin", result);
    }
}
