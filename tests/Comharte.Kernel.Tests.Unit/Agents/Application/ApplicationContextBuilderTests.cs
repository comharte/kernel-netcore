namespace Comharte.Kernel.Tests.Unit.Application;

public class ApplicationContextBuilderTests
{
    private static ApplicationContextBuilder Make(
        StubIdentityProvider? identityProvider = null,
        StubMetadataProvider? metadataProvider = null)
        => new(
            identityProvider ?? new StubIdentityProvider(),
            metadataProvider ?? new StubMetadataProvider());

    // ── SuppressTransaction ───────────────────────────────────────────────

    [Fact]
    public void Build_SuppressTransactionTrue_ContextSuppressTransactionIsTrue()
    {
        var builder = Make();

        var context = builder.Build(
            new ApplicationContextBuilderRequest { SuppressTransaction = true, IsExecutionRequired = true },
            configureIdentity: _ => { },
            configureMetadata: _ => { });

        Assert.True(context.SuppressTransaction);
    }

    [Fact]
    public void Build_SuppressTransactionFalse_ContextSuppressTransactionIsFalse()
    {
        var builder = Make();

        var context = builder.Build(
            new ApplicationContextBuilderRequest { SuppressTransaction = false, IsExecutionRequired = true },
            configureIdentity: _ => { },
            configureMetadata: _ => { });

        Assert.False(context.SuppressTransaction);
    }

    // ── Already-built guard ───────────────────────────────────────────────

    [Fact]
    public void Build_CalledTwice_ThrowsInternalServiceException()
    {
        var builder = Make();
        builder.Build(new ApplicationContextBuilderRequest { SuppressTransaction = false, IsExecutionRequired = true }, _ => { }, _ => { });

        Assert.Throws<InternalServiceException>(() =>
            builder.Build(new ApplicationContextBuilderRequest { SuppressTransaction = false, IsExecutionRequired = true }, _ => { }, _ => { }));
    }

    // ── Configure callbacks ───────────────────────────────────────────────

    [Fact]
    public void Build_ConfigureIdentityAction_IsCalled()
    {
        var identityProvider = new StubIdentityProvider();
        var builder = Make(identityProvider: identityProvider);
        var called = false;

        builder.Build(new ApplicationContextBuilderRequest { SuppressTransaction = false, IsExecutionRequired = true },
            configureIdentity: _ => { called = true; },
            configureMetadata: _ => { });

        Assert.True(called);
    }

    [Fact]
    public void Build_ConfigureMetadataAction_IsCalled()
    {
        var metadataProvider = new StubMetadataProvider();
        var builder = Make(metadataProvider: metadataProvider);
        var called = false;

        builder.Build(new ApplicationContextBuilderRequest { SuppressTransaction = false, IsExecutionRequired = true },
            configureIdentity: _ => { },
            configureMetadata: _ => { called = true; });

        Assert.True(called);
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    internal sealed class StubIdentityProvider : IIdentityProvider
    {
        public IIdentity GetIdentity() => Identity.SYSTEM;
        public void Authenticate(System.Security.Claims.ClaimsPrincipal claimsPrincipal) { }
        public bool TryAuthenticate(System.Security.Claims.ClaimsPrincipal claimsPrincipal) => true;
        public IIdentity AuthenticateSystem() => Identity.SYSTEM;
        public IIdentity AuthenticateAnonymous() => Identity.ANONYMOUS;
        public void ThrowIfNotConfigured() { }
    }

    internal sealed class StubMetadataProvider : IExecutionMetadataProvider
    {
        public IExecutionMetadata Initialize(ExecutionMetadataInitializationRequest request) => new StubMetadata();
        public IExecutionMetadata GetCurrent() => new StubMetadata();
        public void ThrowIfNotInitialized() { }
    }

    private sealed class StubMetadata : IExecutionMetadata
    {
        public string RequestId => Guid.NewGuid().ToString();
        public string CorrelationId => Guid.NewGuid().ToString();
        public string CausationId => string.Empty;
        public string Protocol => "test";
        public string RequestType => "TestRequest";
        public StringValues this[string key] => default;
        public IEnumerable<string> Keys => [];
        public IEnumerable<StringValues> Values => [];
        public int Count => 0;
        public bool ContainsKey(string key) => false;
        public bool TryGetValue(string key, out StringValues value) { value = default; return false; }
        public IEnumerator<KeyValuePair<string, StringValues>> GetEnumerator()
            => Enumerable.Empty<KeyValuePair<string, StringValues>>().GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
