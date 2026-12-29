namespace Comharte.Kernel.Components.Identity;

internal class IdentityProvider : IIdentityProvider
{
    private readonly object _authenticationLock = new();

    private IIdentity _currentIdentity;

    private readonly IEnumerable<IIdentityProviderAuthenticationCallback> _authenticationCallbacks;

    public IdentityProvider(IEnumerable<IIdentityProviderAuthenticationCallback> authenticationCallbacks)
    {
        _currentIdentity = Identity.UNINITIALIZED;
        _authenticationCallbacks = authenticationCallbacks;
    }

    private IIdentity Authenticate(IIdentity identity)
    {
        lock (_authenticationLock)
        {
            if (_currentIdentity.IsAuthenticated)
            {
                throw new InternalServiceCriticalException("An identity is already authenticated. Multiple identities are not supported.");
            }

            if (identity.IdentityType.Equals(IdentityType.UNINITIALIZED))
            {
                throw new InternalServiceCriticalException("Cannot authenticate an uninitialized identity.");
            }

            _currentIdentity = identity;
        }

        foreach (var callback in _authenticationCallbacks)
        {
            callback.OnAuthentication(identity);
        }

        return _currentIdentity;
    }

    public void Authenticate(ClaimsPrincipal claimsPrincipal)
        => Authenticate(new Identity(claimsPrincipal));

    public bool TryAuthenticate(ClaimsPrincipal claimsPrincipal)
    {
        var identity = new Identity(claimsPrincipal);

        if (identity.IsAuthenticated)
        {
            Authenticate(identity);
        }

        return identity.IsAuthenticated;
    }

    public IIdentity AuthenticateSystem()
        => Authenticate(Identity.SYSTEM);

    public IIdentity AuthenticateAnonymous()
        => Authenticate(Identity.ANONYMOUS);

    public IIdentity GetIdentity()
        => _currentIdentity;

    public void ThrowIfNotConfigured()
        => _ = _currentIdentity.IdentityType.Equals(IdentityType.UNINITIALIZED)
            ? throw new InternalServiceException("Identity provider is not configured.")
            : true;
}