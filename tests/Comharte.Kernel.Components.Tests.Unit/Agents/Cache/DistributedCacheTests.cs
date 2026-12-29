namespace Comharte.Kernel.Components.Tests.Unit.Agents.Cache;

public class DistributedCacheTests
{
    private static IDistributedCache Build()
    {
        var services = new ServiceCollection()
            .AddDistributedMemoryCache()
            .AddSingleton<IDistributedCache, DistributedCache>();
        return services.BuildServiceProvider().GetRequiredService<IDistributedCache>();
    }

    [Fact]
    public async Task GetAsync_MissingKey_ReturnsDefault()
    {
        var cache = Build();
        Assert.Null(await cache.GetAsync<string>("missing"));
    }

    [Fact]
    public async Task GetAsync_ExistingKey_ReturnsValue()
    {
        var cache = Build();
        await cache.SetAsync("key", "value");
        Assert.Equal("value", await cache.GetAsync<string>("key"));
    }

    [Fact]
    public async Task SetAsync_OverwritesExistingValue()
    {
        var cache = Build();
        await cache.SetAsync("key", "first");
        await cache.SetAsync("key", "second");
        Assert.Equal("second", await cache.GetAsync<string>("key"));
    }

    [Fact]
    public async Task RemoveAsync_ExistingKey_ValueNoLongerRetrievable()
    {
        var cache = Build();
        await cache.SetAsync("key", "value");
        await cache.RemoveAsync("key");
        Assert.Null(await cache.GetAsync<string>("key"));
    }

    [Fact]
    public async Task RemoveAsync_MissingKey_DoesNotThrow()
    {
        var cache = Build();
        var ex = await Record.ExceptionAsync(() => cache.RemoveAsync("missing"));
        Assert.Null(ex);
    }

    [Fact]
    public async Task SetAsync_SupportsValueTypes()
    {
        var cache = Build();
        await cache.SetAsync("key", 42);
        Assert.Equal(42, await cache.GetAsync<int>("key"));
    }

    [Fact]
    public async Task SetAsync_SupportsComplexTypes()
    {
        var cache = Build();
        await cache.SetAsync("key", new { Name = "test", Score = 100 });
        var result = await cache.GetAsync<System.Text.Json.JsonElement>("key");
        Assert.Equal("test", result.GetProperty("Name").GetString());
    }

    [Fact]
    public async Task GetOrCreateAsync_MissingKey_InvokesFactoryAndCaches()
    {
        var cache = Build();
        var callCount = 0;
        var result = await cache.GetOrCreateAsync("key", () => { callCount++; return Task.FromResult("created"); });
        Assert.Equal("created", result);
        Assert.Equal(1, callCount);
    }

    [Fact]
    public async Task GetOrCreateAsync_ExistingKey_ReturnsValueWithoutCallingFactory()
    {
        var cache = Build();
        await cache.SetAsync("key", "existing");
        var callCount = 0;
        var result = await cache.GetOrCreateAsync("key", () => { callCount++; return Task.FromResult("new"); });
        Assert.Equal("existing", result);
        Assert.Equal(0, callCount);
    }

    [Fact]
    public async Task GetOrCreateAsync_CalledTwiceForMissingKey_FactoryCalledOnce()
    {
        var cache = Build();
        var callCount = 0;
        await cache.GetOrCreateAsync("key", () => { callCount++; return Task.FromResult("value"); });
        await cache.GetOrCreateAsync("key", () => { callCount++; return Task.FromResult("value"); });
        Assert.Equal(1, callCount);
    }
}
