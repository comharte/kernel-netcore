namespace Comharte.Kernel.Tests.Unit.Hosting;

public class HostingRegistrationEndpointsTests
{
    private static IServiceProvider Build(Action<Dictionary<string, string?>>? configureValues = null)
    {
        var values = new Dictionary<string, string?>();
        configureValues?.Invoke(values);

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(values)
            .Build();

        return new ServiceCollection()
            .AddLogging()
            .AddEndpoints(configuration, new StubOptionsConsumer())
            .BuildServiceProvider();
    }

    // ── Context builder ───────────────────────────────────────────────────

    [Fact]
    public void AddEndpoints_RegistersEndpointApplicationContextBuilder_AsScoped()
    {
        var services = new ServiceCollection()
            .AddLogging()
            .AddEndpoints(new ConfigurationBuilder().Build(), new StubOptionsConsumer());

        Assert.Contains(services, d => d.ServiceType == typeof(IEndpointApplicationContextBuilder)
            && d.Lifetime == ServiceLifetime.Scoped);
    }

    // ── No bearer schemes ─────────────────────────────────────────────────

    [Fact]
    public void AddEndpoints_NoBearerSchemes_RegistersAuthenticationBase()
    {
        var sp = Build();

        Assert.NotNull(sp.GetService<IAuthenticationSchemeProvider>());
    }

    [Fact]
    public void AddEndpoints_NoBearerSchemes_RegistersAuthorization()
    {
        var sp = Build();

        Assert.NotNull(sp.GetService<IAuthorizationService>());
    }

    [Fact]
    public async Task AddEndpoints_NoBearerSchemes_RegistersAnonymousPolicy()
    {
        var sp = Build();

        var policyProvider = sp.GetRequiredService<IAuthorizationPolicyProvider>();
        var policy = await policyProvider.GetPolicyAsync(AnonymousPolicy.NAME);

        Assert.NotNull(policy);
    }

    // ── With bearer schemes ───────────────────────────────────────────────

    [Fact]
    public void AddEndpoints_WithBearerSchemes_RegistersAuthentication()
    {
        var sp = Build(v =>
        {
            v["Endpoint:Authentication:Bearer:MyScheme:Authority"] = "https://login.example.com";
            v["Endpoint:Authentication:Bearer:MyScheme:Audience"] = "api";
        });

        Assert.NotNull(sp.GetService<IAuthenticationSchemeProvider>());
    }

    [Fact]
    public void AddEndpoints_WithBearerSchemes_RegistersAuthorization()
    {
        var sp = Build(v =>
        {
            v["Endpoint:Authentication:Bearer:MyScheme:Authority"] = "https://login.example.com";
            v["Endpoint:Authentication:Bearer:MyScheme:Audience"] = "api";
        });

        Assert.NotNull(sp.GetService<IAuthorizationService>());
    }

    [Fact]
    public void AddEndpoints_WithBearerSchemes_RegistersClaimsTransformation()
    {
        var sp = Build(v =>
        {
            v["Endpoint:Authentication:Bearer:MyScheme:Authority"] = "https://login.example.com";
            v["Endpoint:Authentication:Bearer:MyScheme:Audience"] = "api";
        });

        Assert.NotNull(sp.GetService<IClaimsTransformation>());
    }

    [Fact]
    public void AddEndpoints_NoBearerSchemes_DoesNotRegisterCustomClaimsTransformation()
    {
        var services = new ServiceCollection()
            .AddLogging()
            .AddEndpoints(new ConfigurationBuilder().Build(), new StubOptionsConsumer());

        Assert.DoesNotContain(services, d => d.ServiceType == typeof(IClaimsTransformation)
            && d.ImplementationType == typeof(ClaimsTransformation));
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    private sealed class StubOptionsConsumer : IServiceRegistrationOptions
    {
        public ILogger DiagnosticLogger => NullLogger.Instance;
        public Action<TOptions>? GetOptionsBuilder<TOptions>() where TOptions : class => null;
    }
}
