namespace Comharte.Kernel.Components.Tests.Unit.Agents.Cache;

public class InMemoryCacheTests
{
    private static IInMemoryCache Build()
    {
        var services = new ServiceCollection().AddMemoryCache().AddSingleton<IInMemoryCache, InMemoryCache>();
        return services.BuildServiceProvider().GetRequiredService<IInMemoryCache>();
    }

    [Fact]
    public void Get_MissingKey_ReturnsDefault()
    {
        var cache = Build();
        Assert.Null(cache.Get<string>("missing"));
    }

    [Fact]
    public void Get_ExistingKey_ReturnsValue()
    {
        var cache = Build();
        cache.Set("key", "value");
        Assert.Equal("value", cache.Get<string>("key"));
    }

    [Fact]
    public void TryGet_MissingKey_ReturnsFalse()
    {
        var cache = Build();
        Assert.False(cache.TryGet<string>("missing", out _));
    }

    [Fact]
    public void TryGet_ExistingKey_ReturnsTrueAndValue()
    {
        var cache = Build();
        cache.Set("key", 42);
        var found = cache.TryGet<int>("key", out var value);
        Assert.True(found);
        Assert.Equal(42, value);
    }

    [Fact]
    public void Set_OverwritesExistingValue()
    {
        var cache = Build();
        cache.Set("key", "first");
        cache.Set("key", "second");
        Assert.Equal("second", cache.Get<string>("key"));
    }

    [Fact]
    public void Remove_ExistingKey_ValueNoLongerRetrievable()
    {
        var cache = Build();
        cache.Set("key", "value");
        cache.Remove("key");
        Assert.Null(cache.Get<string>("key"));
    }

    [Fact]
    public void Remove_MissingKey_DoesNotThrow()
    {
        var cache = Build();
        var ex = Record.Exception(() => { cache.Remove("missing"); });
        Assert.Null(ex);
    }

    [Fact]
    public void GetOrCreate_MissingKey_InvokesFactoryAndCaches()
    {
        var cache = Build();
        var callCount = 0;
        var result = cache.GetOrCreate("key", () => { callCount++; return "created"; });
        Assert.Equal("created", result);
        Assert.Equal(1, callCount);
    }

    [Fact]
    public void GetOrCreate_ExistingKey_ReturnsValueWithoutCallingFactory()
    {
        var cache = Build();
        cache.Set("key", "existing");
        var callCount = 0;
        var result = cache.GetOrCreate("key", () => { callCount++; return "new"; });
        Assert.Equal("existing", result);
        Assert.Equal(0, callCount);
    }

    [Fact]
    public void GetOrCreate_CalledTwiceForMissingKey_FactoryCalledOnce()
    {
        var cache = Build();
        var callCount = 0;
        cache.GetOrCreate("key", () => { callCount++; return "value"; });
        cache.GetOrCreate("key", () => { callCount++; return "value"; });
        Assert.Equal(1, callCount);
    }

    [Fact]
    public void Set_SupportsValueTypes()
    {
        var cache = Build();
        cache.Set("key", 99);
        Assert.Equal(99, cache.Get<int>("key"));
    }

    [Fact]
    public void Set_SupportsComplexTypes()
    {
        var cache = Build();
        var obj = new { Name = "test", Value = 1 };
        cache.Set("key", obj);
        Assert.Same(obj, cache.Get<object>("key"));
    }
}
