namespace Comharte.Kernel.Hosting.Endpoints.Security.Authentication;

internal sealed class ClaimsTransformation : IClaimsTransformation
{
    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        if (principal.Identity is not ClaimsIdentity identity)
            throw new AccessDeniedException("Could not transform claims.");

        var globalId = principal.FirstOrDefaultClaimValue<string>(SecurityConstants.WellKnownClaimTypes.GlobalId);
        if (!string.IsNullOrWhiteSpace(globalId))
            SetClaims(identity, IdentityClaimTypes.GLOBAL_ID, globalId);

        var name = principal.Identity.Name
            ?? principal.FirstOrDefaultClaimValue<string?>(SecurityConstants.WellKnownClaimTypes.Name);
        if (!string.IsNullOrWhiteSpace(name))
            SetClaims(identity, IdentityClaimTypes.NAME, name);

        var email = principal.FirstOrDefaultClaimValue<string?>(SecurityConstants.WellKnownClaimTypes.Email);
        if (!string.IsNullOrWhiteSpace(email))
            SetClaims(identity, IdentityClaimTypes.EMAIL, email);

        SetClaims(identity, IdentityClaimTypes.GROUP,
            [.. principal.SearchClaimValues<string>(SecurityConstants.WellKnownClaimTypes.Group)]);

        SetClaims(identity, IdentityClaimTypes.ROLE,
            [.. principal.SearchClaimValues<string>(SecurityConstants.WellKnownClaimTypes.Role)]);

        SetClaims(identity, IdentityClaimTypes.PERMISSION,
            [.. principal.SearchClaimValues<string>(SecurityConstants.WellKnownClaimTypes.Permission)]);

        SetClaims(identity, IdentityClaimTypes.ORGANIZATION,
            [.. principal.SearchClaimValues<string>(SecurityConstants.WellKnownClaimTypes.Organization)]);

        SetClaims(identity, IdentityClaimTypes.SUBSCRIPTION,
            [.. principal.SearchClaimValues<string>(SecurityConstants.WellKnownClaimTypes.Subscription)]);

        var identityType = principal.Claims.Any(c => c.Type.Equals("scp", StringComparison.OrdinalIgnoreCase))
            ? IdentityType.USER
            : IdentityType.SERVICE;

        SetClaims(identity, IdentityClaimTypes.IDENTITY_TYPE, identityType.ToString());

        return Task.FromResult(principal);
    }

    private static void SetClaims(ClaimsIdentity identity, string claimType, params string[] claimValues)
    {
        foreach (var claim in identity.FindAll(claimType).ToList())
            identity.RemoveClaim(claim);

        foreach (var claimValue in claimValues)
            identity.AddClaim(new Claim(claimType, claimValue));
    }
}
