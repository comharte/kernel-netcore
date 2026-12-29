namespace Comharte.Kernel.Components.Identity;

public interface IIdentityProvider
{
    public IIdentity GetIdentity();

    public void Authenticate(ClaimsPrincipal claimsPrincipal);

    public bool TryAuthenticate(ClaimsPrincipal claimsPrincipal);

    public IIdentity AuthenticateSystem();

    public IIdentity AuthenticateAnonymous();

    public void ThrowIfNotConfigured();
}
