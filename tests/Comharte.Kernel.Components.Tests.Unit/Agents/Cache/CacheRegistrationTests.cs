namespace Comharte.Kernel.Components.Tests.Unit.Agents.Cache;

public class CacheRegistrationTests
{
    private static IConfiguration EmptyConfig()
        => new ConfigurationBuilder().Build();

    private static IConfiguration CacheConfig(string connectionString)
        => new ConfigurationBuilder()
            .AddInMemoryCollection([new KeyValuePair<string, string?>("Cache:ConnectionString", connectionString)])
            .Build();

    [Fact]
    public void AddInMemoryCache_RegistersIInMemoryCache()
    {
        var services = new ServiceCollection().AddInMemoryCache();
        Assert.NotNull(services.BuildServiceProvider().GetService<IInMemoryCache>());
    }

    [Fact]
    public void AddInMemoryCache_ReturnsSameServiceCollection()
    {
        var services = new ServiceCollection();
        Assert.Same(services, services.AddInMemoryCache());
    }

    [Fact]
    public void AddInMemoryCache_CalledTwice_ThrowsConfigurationException()
    {
        var services = new ServiceCollection().AddInMemoryCache();
        Assert.Throws<ConfigurationException>(() => { services.AddInMemoryCache(); });
    }

    [Fact]
    public void AddDistributedCache_NoCacheConfig_RegistersIDistributedCache()
    {
        var services = new ServiceCollection().AddDistributedCache(EmptyConfig());
        Assert.NotNull(services.BuildServiceProvider().GetService<IDistributedCache>());
    }

    [Fact]
    public void AddDistributedCache_NoCacheConfig_UsesInMemoryFallback()
    {
        var services = new ServiceCollection().AddDistributedCache(EmptyConfig());
        Assert.True(services.IsRegistered<MsIDistributedCache>());
    }

    [Fact]
    public void AddDistributedCache_ReturnsSameServiceCollection()
    {
        var services = new ServiceCollection();
        Assert.Same(services, services.AddDistributedCache(EmptyConfig()));
    }

    [Fact]
    public void AddDistributedCache_CalledTwice_ThrowsConfigurationException()
    {
        var services = new ServiceCollection().AddDistributedCache(EmptyConfig());
        Assert.Throws<ConfigurationException>(() => { services.AddDistributedCache(EmptyConfig()); });
    }

    [Fact]
    public void AddDistributedCache_WithValidConnectionString_RegistersIDistributedCache()
    {
        var services = new ServiceCollection().AddDistributedCache(CacheConfig("localhost:6379"));
        Assert.NotNull(services.BuildServiceProvider().GetService<IDistributedCache>());
    }

    [Fact]
    public void AddDistributedCache_WithEmptyConnectionString_ThrowsConfigurationException()
    {
        var services = new ServiceCollection();
        Assert.Throws<ConfigurationException>(() => { services.AddDistributedCache(CacheConfig(string.Empty)); });
    }

    [Fact]
    public void AddDistributedCache_OptionsAction_IsInvoked()
    {
        var invoked = false;
        new ServiceCollection().AddDistributedCache(EmptyConfig(), options => { invoked = true; });
        Assert.True(invoked);
    }

    [Fact]
    public void AddDistributedCache_NullOptionsAction_DoesNotThrow()
    {
        var ex = Record.Exception(() => { new ServiceCollection().AddDistributedCache(EmptyConfig(), null); });
        Assert.Null(ex);
    }
}
