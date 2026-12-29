namespace Comharte.Kernel.Hosting.Endpoints.Security.Authentication;

public static class ClaimsPrincipalExtensions
{
    public static List<T> SearchClaimValues<T>(this ClaimsPrincipal principal, params string[] claimTypes)
        => principal.Claims.SearchClaims<T>(claimTypes);

    private static bool TryGetClaimValue<T>(this ClaimsPrincipal principal, bool singleRequired, out T value, params string[] claimTypes)
    {
        var values = principal.SearchClaimValues<T>(claimTypes);

        if (values.Count == 0)
        {
            value = default!;
            return false;
        }

        if (values.Count > 1 && singleRequired)
            throw new AccessDeniedException($"Multiple claims found for types: {string.Join(", ", claimTypes)}");

        value = values[0];
        return true;
    }

    public static T SingleClaimValue<T>(this ClaimsPrincipal principal, params string[] claimTypes)
        => principal.TryGetClaimValue<T>(true, out var value, claimTypes)
            ? value
            : throw new AccessDeniedException($"No claims found for types: {string.Join(", ", claimTypes)}");

    public static T FirstClaimValue<T>(this ClaimsPrincipal principal, params string[] claimTypes)
        => principal.TryGetClaimValue<T>(false, out var value, claimTypes)
            ? value
            : throw new AccessDeniedException($"No claims found for types: {string.Join(", ", claimTypes)}");

    public static T? SingleOrDefaultClaimValue<T>(this ClaimsPrincipal principal, params string[] claimTypes)
    {
        principal.TryGetClaimValue<T>(true, out var value, claimTypes);
        return value;
    }

    public static T? FirstOrDefaultClaimValue<T>(this ClaimsPrincipal principal, params string[] claimTypes)
    {
        principal.TryGetClaimValue<T>(false, out var value, claimTypes);
        return value;
    }
}
