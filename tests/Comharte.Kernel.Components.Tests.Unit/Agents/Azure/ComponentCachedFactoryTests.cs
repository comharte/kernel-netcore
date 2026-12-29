namespace Comharte.Kernel.Components.Tests.Unit.Agents.Azure;

public class ComponentCachedFactoryTests
{
    private sealed class TestComponent(string id) : IDisposable
    {
        public string Id { get; } = id;
        public bool IsDisposed { get; private set; }
        public void Dispose() => IsDisposed = true;
    }

    private sealed class AsyncTestComponent(string id) : IAsyncDisposable
    {
        public string Id { get; } = id;
        public bool IsDisposed { get; private set; }
        public ValueTask DisposeAsync()
        {
            IsDisposed = true;
            return ValueTask.CompletedTask;
        }
    }

    private sealed class TestFactory(Func<string, TestComponent> create, Func<TestComponent, bool>? isValid = null)
        : ComponentCachedFactory<TestComponent, string>
    {
        protected override TestComponent Create(string key) => create(key);
        protected override bool IsValid(TestComponent component) => isValid?.Invoke(component) ?? !component.IsDisposed;
    }

    private sealed class AsyncTestFactory(Func<string, AsyncTestComponent> create, Func<AsyncTestComponent, bool>? isValid = null)
        : ComponentCachedFactory<AsyncTestComponent, string>
    {
        protected override AsyncTestComponent Create(string key) => create(key);
        protected override bool IsValid(AsyncTestComponent component) => isValid?.Invoke(component) ?? !component.IsDisposed;
    }

    [Fact]
    public void Obtain_NewKey_CreatesComponent()
    {
        var factory = new TestFactory(key => new TestComponent(key));
        var result = factory.Obtain("a");
        Assert.Equal("a", result.Id);
    }

    [Fact]
    public void Obtain_SameKey_ReturnsCachedInstance()
    {
        var factory = new TestFactory(key => new TestComponent(key));
        var first = factory.Obtain("a");
        var second = factory.Obtain("a");
        Assert.Same(first, second);
    }

    [Fact]
    public void Obtain_DifferentKeys_ReturnsDifferentInstances()
    {
        var factory = new TestFactory(key => new TestComponent(key));
        var a = factory.Obtain("a");
        var b = factory.Obtain("b");
        Assert.NotSame(a, b);
    }

    [Fact]
    public void Obtain_InvalidCachedComponent_CreatesNewComponent()
    {
        var factory = new TestFactory(key => new TestComponent(key), isValid: c => !c.IsDisposed);
        var first = factory.Obtain("a");
        first.Dispose();
        var second = factory.Obtain("a");
        Assert.NotSame(first, second);
    }

    [Fact]
    public void Obtain_InvalidCachedComponent_DisposesOldComponent()
    {
        var factory = new TestFactory(key => new TestComponent(key), isValid: c => !c.IsDisposed);
        var first = factory.Obtain("a");
        first.Dispose();
        _ = factory.Obtain("a");
        Assert.True(first.IsDisposed);
    }

    [Fact]
    public void Obtain_InvalidAsyncDisposableComponent_DisposesOldComponent()
    {
        var isValid = true;
        var factory = new AsyncTestFactory(key => new AsyncTestComponent(key), isValid: _ => isValid);
        var first = factory.Obtain("a");
        isValid = false;
        _ = factory.Obtain("a");
        Assert.True(first.IsDisposed);
    }

    [Fact]
    public void Obtain_NonDisposableComponent_DoesNotThrowOnEviction()
    {
        var isValid = true;
        var factory = new NonDisposableFactory(_ => new object(), _ => isValid);
        _ = factory.Obtain("a");
        isValid = false;
        var ex = Record.Exception(() => { factory.Obtain("a"); });
        Assert.Null(ex);
    }

    private sealed class NonDisposableFactory(Func<string, object> create, Func<object, bool> isValid)
        : ComponentCachedFactory<object, string>
    {
        protected override object Create(string key) => create(key);
        protected override bool IsValid(object component) => isValid(component);
    }

    [Fact]
    public void ObtainMany_ReturnsComponentForEachKey()
    {
        var factory = new TestFactory(key => new TestComponent(key));
        var results = factory.Obtain(["a", "b", "c"]).ToList();
        Assert.Equal(3, results.Count);
        Assert.Equal("a", results[0].Id);
        Assert.Equal("b", results[1].Id);
        Assert.Equal("c", results[2].Id);
    }

    [Fact]
    public void ObtainMany_SameKeyCachedAcrossCalls()
    {
        var factory = new TestFactory(key => new TestComponent(key));
        var first = factory.Obtain("a");
        var results = factory.Obtain(["a"]).ToList();
        Assert.Same(first, results[0]);
    }

    [Fact]
    public void ImplementsInterface()
    {
        var factory = new TestFactory(key => new TestComponent(key));
        Assert.IsAssignableFrom<IComponentCachedFactory<TestComponent, string>>(factory);
    }
}
