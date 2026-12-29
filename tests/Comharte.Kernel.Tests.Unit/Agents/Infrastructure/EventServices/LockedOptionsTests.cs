using Comharte.Kernel.Components.Options;

namespace Comharte.Kernel.Tests.Unit.Infrastructure.EventServices;

public class LockedOptionsTests
{
    // ── Before lock ───────────────────────────────────────────────────────

    [Fact]
    public void ThrowIfLocked_BeforeLock_DoesNotThrow()
    {
        var options = new TestOptions();

        var ex = Record.Exception(() => options.ExposedThrowIfLocked());

        Assert.Null(ex);
    }

    [Fact]
    public void ThrowIfLockedValue_BeforeLock_ReturnsValue()
    {
        var options = new TestOptions();

        var result = options.ExposedThrowIfLocked(42);

        Assert.Equal(42, result);
    }

    [Fact]
    public void ThrowIfLockedAction_BeforeLock_ExecutesAction()
    {
        var options = new TestOptions();
        var executed = false;

        options.ExposedThrowIfLocked(() => executed = true);

        Assert.True(executed);
    }

    [Fact]
    public void ThrowIfLockedBuilder_BeforeLock_ReturnsBuilderResult()
    {
        var options = new TestOptions();

        var result = options.ExposedThrowIfLocked(() => "built");

        Assert.Equal("built", result);
    }

    // ── After lock ────────────────────────────────────────────────────────

    [Fact]
    public void ThrowIfLocked_AfterLock_ThrowsInternalServiceException()
    {
        var options = new TestOptions();
        options.ExposedLock();

        Assert.Throws<InternalServiceException>(() => options.ExposedThrowIfLocked());
    }

    [Fact]
    public void ThrowIfLockedValue_AfterLock_ThrowsInternalServiceException()
    {
        var options = new TestOptions();
        options.ExposedLock();

        Assert.Throws<InternalServiceException>(() => options.ExposedThrowIfLocked(42));
    }

    [Fact]
    public void ThrowIfLockedAction_AfterLock_ThrowsInternalServiceException()
    {
        var options = new TestOptions();
        options.ExposedLock();

        Assert.Throws<InternalServiceException>(() => options.ExposedThrowIfLocked(() => { }));
    }

    [Fact]
    public void ThrowIfLockedBuilder_AfterLock_ThrowsInternalServiceException()
    {
        var options = new TestOptions();
        options.ExposedLock();

        Assert.Throws<InternalServiceException>(() => options.ExposedThrowIfLocked(() => "built"));
    }

    [Fact]
    public void ThrowIfLocked_ErrorMessage_ContainsTypeName()
    {
        var options = new TestOptions();
        options.ExposedLock();

        var ex = Assert.Throws<InternalServiceException>(() => options.ExposedThrowIfLocked());

        Assert.Contains(nameof(TestOptions), ex.Message);
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    private sealed class TestOptions : LockedOptions
    {
        public void ExposedLock() => Lock();
        public void ExposedThrowIfLocked() => ThrowIfLocked();
        public T ExposedThrowIfLocked<T>(T value) => ThrowIfLocked(value);
        public void ExposedThrowIfLocked(Action action) => ThrowIfLocked(action);
        public T ExposedThrowIfLocked<T>(Func<T> builder) => ThrowIfLocked(builder);
    }
}
