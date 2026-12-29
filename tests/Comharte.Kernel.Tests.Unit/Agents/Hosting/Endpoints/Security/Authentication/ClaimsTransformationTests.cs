namespace Comharte.Kernel.Tests.Unit.Hosting.Endpoints.Security.Authentication;

public class ClaimsTransformationTests
{
    private static ClaimsPrincipal Principal(params Claim[] claims)
        => new(new ClaimsIdentity(claims, "Bearer"));

    private static async Task<ClaimsPrincipal> Transform(ClaimsPrincipal principal)
        => await new ClaimsTransformation().TransformAsync(principal);

    // ── Guard ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task TransformAsync_Throws_WhenPrincipalHasNoIdentity()
    {
        var principal = new ClaimsPrincipal(); // no identities — Identity is null

        await Assert.ThrowsAsync<AccessDeniedException>(
            () => new ClaimsTransformation().TransformAsync(principal));
    }

    // ── GLOBAL_ID ─────────────────────────────────────────────────────────

    [Fact]
    public async Task TransformAsync_MapsSubToGlobalId()
    {
        var id = Guid.NewGuid();
        var principal = Principal(new Claim("sub", id.ToString()), new Claim("scp", "read"));

        var result = await Transform(principal);

        Assert.Equal(id.ToString(), result.FindFirstValue(IdentityClaimTypes.GLOBAL_ID));
    }

    [Fact]
    public async Task TransformAsync_MapsOidToGlobalId_WhenNoSub()
    {
        var id = Guid.NewGuid();
        var principal = Principal(new Claim("oid", id.ToString()), new Claim("scp", "read"));

        var result = await Transform(principal);

        Assert.Equal(id.ToString(), result.FindFirstValue(IdentityClaimTypes.GLOBAL_ID));
    }

    // ── IDENTITY_TYPE ─────────────────────────────────────────────────────

    [Fact]
    public async Task TransformAsync_SetsUser_WhenScpPresent()
    {
        var principal = Principal(new Claim("sub", Guid.NewGuid().ToString()), new Claim("scp", "read"));

        var result = await Transform(principal);

        Assert.Equal(IdentityType.USER.ToString(), result.FindFirstValue(IdentityClaimTypes.IDENTITY_TYPE));
    }

    [Fact]
    public async Task TransformAsync_SetsService_WhenScpAbsent()
    {
        var principal = Principal(new Claim("sub", Guid.NewGuid().ToString()));

        var result = await Transform(principal);

        Assert.Equal(IdentityType.SERVICE.ToString(), result.FindFirstValue(IdentityClaimTypes.IDENTITY_TYPE));
    }

    [Theory]
    [InlineData("scp")]
    [InlineData("SCP")]
    [InlineData("Scp")]
    public async Task TransformAsync_SetsUser_WhenScpPresent_CaseInsensitive(string claimType)
    {
        var principal = Principal(new Claim("sub", Guid.NewGuid().ToString()), new Claim(claimType, "read"));

        var result = await Transform(principal);

        Assert.Equal(IdentityType.USER.ToString(), result.FindFirstValue(IdentityClaimTypes.IDENTITY_TYPE));
    }

    // ── NAME / EMAIL ──────────────────────────────────────────────────────

    [Fact]
    public async Task TransformAsync_MapsName()
    {
        var principal = Principal(new Claim("name", "Alice"), new Claim("scp", "read"));

        var result = await Transform(principal);

        Assert.Equal("Alice", result.FindFirstValue(IdentityClaimTypes.NAME));
    }

    [Fact]
    public async Task TransformAsync_MapsEmail()
    {
        var principal = Principal(new Claim("email", "alice@example.com"), new Claim("scp", "read"));

        var result = await Transform(principal);

        Assert.Equal("alice@example.com", result.FindFirstValue(IdentityClaimTypes.EMAIL));
    }

    // ── Multi-value claims ────────────────────────────────────────────────

    [Fact]
    public async Task TransformAsync_MapsMultipleRoles()
    {
        var principal = Principal(
            new Claim("sub", Guid.NewGuid().ToString()),
            new Claim("scp", "read"),
            new Claim("roles", "Admin"),
            new Claim("roles", "Editor"));

        var result = await Transform(principal);

        var roles = result.FindAll(IdentityClaimTypes.ROLE).Select(c => c.Value).ToList();
        Assert.Contains("Admin", roles);
        Assert.Contains("Editor", roles);
    }

}
