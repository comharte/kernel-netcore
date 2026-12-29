using Comharte.Kernel.Components.Http.WellKnownHeaders;

namespace Comharte.Kernel.Components.Tests.Unit.Agents.Http.WellKnownHeaders;

public class WellKnownHeadersRegistrationTests
{
    // ── AddHttpWellKnownHeadersDefaultsIfNotRegistered ────────────────────

    [Fact]
    public void AddDefaults_RegistersIHttpWellKnownHeaders()
    {
        var sp = Build();

        Assert.NotNull(sp.GetRequiredService<IHttpWellKnownHeaders>());
    }

    [Fact]
    public void AddDefaults_RegistersIHttpWellKnownProtectedHeaders()
    {
        var sp = Build();

        Assert.NotNull(sp.GetRequiredService<IHttpWellKnownProtectedHeaders>());
    }

    [Fact]
    public void AddDefaults_BothInterfacesResolveSameInstance()
    {
        var sp = Build();

        var headers = sp.GetRequiredService<IHttpWellKnownHeaders>();
        var protectedHeaders = sp.GetRequiredService<IHttpWellKnownProtectedHeaders>();

        Assert.Same(headers, protectedHeaders);
    }

    [Fact]
    public void AddDefaults_IHttpWellKnownHeaders_AlreadyRegistered_DoesNotOverride()
    {
        var custom = new CustomHeaders();
        var sp = new ServiceCollection()
            .AddSingleton<IHttpWellKnownHeaders>(custom)
            .AddHttpWellKnownHeadersDefaultsIfNotRegistered()
            .BuildServiceProvider();

        Assert.Same(custom, sp.GetRequiredService<IHttpWellKnownHeaders>());
    }

    [Fact]
    public void AddDefaults_IHttpWellKnownProtectedHeaders_AlreadyRegistered_DoesNotOverride()
    {
        var custom = new CustomProtectedHeaders();
        var sp = new ServiceCollection()
            .AddSingleton<IHttpWellKnownProtectedHeaders>(custom)
            .AddHttpWellKnownHeadersDefaultsIfNotRegistered()
            .BuildServiceProvider();

        Assert.Same(custom, sp.GetRequiredService<IHttpWellKnownProtectedHeaders>());
    }

    // ── Helpers ───────────────────────────────────────────────────────────

    private static IServiceProvider Build()
        => new ServiceCollection()
            .AddHttpWellKnownHeadersDefaultsIfNotRegistered()
            .BuildServiceProvider();

    private sealed class CustomHeaders : IHttpWellKnownHeaders
    {
        public bool TryFindCorrelationId(Microsoft.AspNetCore.Http.IHeaderDictionary request, [System.Diagnostics.CodeAnalysis.MaybeNullWhen(false)] out string correlationId) { correlationId = null; return false; }
        public bool TryFindRequestId(Microsoft.AspNetCore.Http.IHeaderDictionary request, [System.Diagnostics.CodeAnalysis.MaybeNullWhen(false)] out string requestId) { requestId = null; return false; }
        public bool TryFindCausationId(Microsoft.AspNetCore.Http.IHeaderDictionary request, [System.Diagnostics.CodeAnalysis.MaybeNullWhen(false)] out string causationId) { causationId = null; return false; }
    }

    private sealed class CustomProtectedHeaders : IHttpWellKnownProtectedHeaders
    {
        public bool IsProtected(string headerName) => false;
    }
}
