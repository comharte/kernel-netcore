namespace Comharte.Kernel.Components.Identity;

public interface IIdentityProviderAuthenticationCallback
{
    public void OnAuthentication(IIdentity identity);
}
