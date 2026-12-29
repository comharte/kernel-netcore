namespace Comharte.Kernel.Components.Tests.Unit.Agents.Azure.Identity;

public class AzureIdentityRegistrationTests
{
    private static IConfiguration BuildConfig(string authType = "DefaultIdentity")
        => new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["AzureIdentity:Default:AuthType"] = authType,
            })
            .Build();

    private static IConfiguration BuildEmptyConfig()
        => new ConfigurationBuilder().Build();

    // ── AddAzureIdentity ──────────────────────────────────────────────────

    [Fact]
    public void AddAzureIdentity_MissingConfigSection_DefaultOptions_RegistersProvider()
    {
        var services = new ServiceCollection();
        services.AddAzureIdentity(BuildEmptyConfig());
        Assert.Contains(services, d => d.ServiceType == typeof(IAzureIdentityProvider));
    }

    [Fact]
    public void AddAzureIdentity_MissingConfigSection_DefaultOptions_ResultIsDefaultProvider()
    {
        var services = new ServiceCollection();
        services.AddAzureIdentity(BuildEmptyConfig(), null, out var result);
        Assert.True(result.IsDefaultProvider);
    }

    [Fact]
    public void AddAzureIdentity_MissingConfigSection_UseDefaultFalse_ThrowsConfigurationException()
    {
        var services = new ServiceCollection();
        Assert.Throws<ConfigurationException>(() =>
            services.AddAzureIdentity(BuildEmptyConfig(), o => o.UseDefaultIfConfigurationNotFound = false, out _));
    }

    [Fact]
    public void AddAzureIdentity_ValidConfig_ResultIsNotDefaultProvider()
    {
        var services = new ServiceCollection();
        services.AddAzureIdentity(BuildConfig(), null, out var result);
        Assert.False(result.IsDefaultProvider);
    }

    [Fact]
    public void AddAzureIdentity_CalledTwice_ThrowsConfigurationException()
    {
        var services = new ServiceCollection();
        services.AddAzureIdentity(BuildConfig());
        Assert.Throws<ConfigurationException>(() => services.AddAzureIdentity(BuildConfig()));
    }

    [Fact]
    public void AddAzureIdentity_ValidConfig_RegistersIAzureIdentityProvider()
    {
        var services = new ServiceCollection();
        services.AddAzureIdentity(BuildConfig());
        Assert.Contains(services, d => d.ServiceType == typeof(IAzureIdentityProvider));
    }

    [Fact]
    public void AddAzureIdentity_ValidConfig_RegistersIAzureIdentity()
    {
        var services = new ServiceCollection();
        services.AddAzureIdentity(BuildConfig());
        Assert.Contains(services, d => d.ServiceType == typeof(IAzureIdentity));
    }

    // ── CreateAzureIdentityProvider ───────────────────────────────────────

    [Fact]
    public void CreateAzureIdentityProvider_MissingConfigSection_ReturnsDefaultProvider()
    {
        var provider = BuildEmptyConfig().CreateAzureIdentityProvider();
        Assert.NotNull(provider);
    }

    [Fact]
    public void CreateAzureIdentityProvider_MissingConfigSection_ResultIsDefaultProvider()
    {
        BuildEmptyConfig().CreateAzureIdentityProvider(null, out var result);
        Assert.True(result.IsDefaultProvider);
    }

    [Fact]
    public void CreateAzureIdentityProvider_MissingConfigSection_UseDefaultFalse_ThrowsConfigurationException()
    {
        Assert.Throws<ConfigurationException>(() =>
            BuildEmptyConfig().CreateAzureIdentityProvider(o => o.UseDefaultIfConfigurationNotFound = false, out _));
    }

    [Fact]
    public void CreateAzureIdentityProvider_ValidConfig_ResultIsNotDefaultProvider()
    {
        BuildConfig().CreateAzureIdentityProvider(null, out var result);
        Assert.False(result.IsDefaultProvider);
    }

    [Fact]
    public void CreateAzureIdentityProvider_InvalidConfig_ThrowsConfigurationException()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["AzureIdentity:Other:AuthType"] = "Default",
            })
            .Build();

        Assert.Throws<ConfigurationException>(() => config.CreateAzureIdentityProvider());
    }
}
