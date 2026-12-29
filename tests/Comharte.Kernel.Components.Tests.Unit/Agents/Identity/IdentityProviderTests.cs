namespace Comharte.Kernel.Components.Tests.Unit.Agents.Identity;

public class IdentityProviderTests
{
    private static ClaimsPrincipal BuildPrincipal(IdentityType type)
    {
        var id = type == IdentityType.ANONYMOUS ? Guid.Empty : Guid.NewGuid();
        var claims = new[]
        {
            new Claim(IdentityClaimTypes.GLOBAL_ID, id.ToString()),
            new Claim(IdentityClaimTypes.IDENTITY_TYPE, type.ToString()),
        };
        return new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
    }

    [Fact]
    public void GetIdentity_BeforeAuthentication_ReturnsUninitialized()
    {
        var provider = new IdentityProvider([]);

        var identity = provider.GetIdentity();

        Assert.False(identity.IsAuthenticated);
        Assert.Equal(IdentityType.UNINITIALIZED, identity.IdentityType);
    }

    [Fact]
    public void Authenticate_ValidPrincipal_SetsIdentity()
    {
        var provider = new IdentityProvider([]);
        var principal = BuildPrincipal(IdentityType.USER);

        provider.Authenticate(principal);

        var identity = provider.GetIdentity();
        Assert.True(identity.IsAuthenticated);
        Assert.Equal(IdentityType.USER, identity.IdentityType);
    }

    [Fact]
    public void Authenticate_WhenAlreadyAuthenticated_Throws()
    {
        var provider = new IdentityProvider([]);
        provider.Authenticate(BuildPrincipal(IdentityType.USER));

        Assert.Throws<InternalServiceCriticalException>(() => provider.Authenticate(BuildPrincipal(IdentityType.USER)));
    }

    [Fact]
    public void Authenticate_AnonymousPrincipal_SetsAnonymousIdentity()
    {
        var provider = new IdentityProvider([]);
        var principal = BuildPrincipal(IdentityType.ANONYMOUS);

        provider.Authenticate(principal);

        var identity = provider.GetIdentity();
        Assert.False(identity.IsAuthenticated);
        Assert.Equal(IdentityType.ANONYMOUS, identity.IdentityType);
    }

    [Fact]
    public void AuthenticateSystem_SetsSystemIdentity()
    {
        var provider = new IdentityProvider([]);

        provider.AuthenticateSystem();

        var identity = provider.GetIdentity();
        Assert.True(identity.IsAuthenticated);
        Assert.Equal(IdentityType.SYSTEM, identity.IdentityType);
    }

    [Fact]
    public void TryAuthenticate_ValidPrincipal_ReturnsTrueAndSetsIdentity()
    {
        var provider = new IdentityProvider([]);
        var principal = BuildPrincipal(IdentityType.USER);

        var result = provider.TryAuthenticate(principal);

        Assert.True(result);
        Assert.True(provider.GetIdentity().IsAuthenticated);
    }

    [Fact]
    public void TryAuthenticate_AnonymousPrincipal_ReturnsFalseAndKeepsAnonymous()
    {
        var provider = new IdentityProvider([]);
        var principal = BuildPrincipal(IdentityType.ANONYMOUS);

        var result = provider.TryAuthenticate(principal);

        Assert.False(result);
        Assert.False(provider.GetIdentity().IsAuthenticated);
    }

    [Fact]
    public void Authenticate_InvokesRegisteredCallbacks()
    {
        var callbackInvoked = false;
        IIdentity? receivedIdentity = null;

        var callback = new TestCallback(identity =>
        {
            callbackInvoked = true;
            receivedIdentity = identity;
        });

        var provider = new IdentityProvider([callback]);
        var principal = BuildPrincipal(IdentityType.USER);

        provider.Authenticate(principal);

        Assert.True(callbackInvoked);
        Assert.NotNull(receivedIdentity);
        Assert.Equal(IdentityType.USER, receivedIdentity.IdentityType);
    }

    [Fact]
    public void Authenticate_InvokesMultipleCallbacksInOrder()
    {
        var order = new List<int>();
        var provider = new IdentityProvider(
        [
            new TestCallback(_ => order.Add(1)),
            new TestCallback(_ => order.Add(2)),
        ]);

        provider.Authenticate(BuildPrincipal(IdentityType.SERVICE));

        Assert.Equal([1, 2], order);
    }

    private sealed class TestCallback(Action<IIdentity> onAuthentication) : IIdentityProviderAuthenticationCallback
    {
        public void OnAuthentication(IIdentity identity) => onAuthentication(identity);
    }
}
