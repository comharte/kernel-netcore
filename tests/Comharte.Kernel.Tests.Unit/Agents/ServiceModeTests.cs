namespace Comharte.Kernel.Tests.Unit;

public class ServiceModeTests
{
    // ── Well-known instances ──────────────────────────────────────────────

    [Fact]
    public void SERVER_HasServerEnabled()
    {
        Assert.True(ServiceMode.SERVER.ServerEnabled);
        Assert.True(ServiceMode.SERVER.QueryEnabled);
        Assert.True(ServiceMode.SERVER.CommandEnabled);
        Assert.False(ServiceMode.SERVER.WorkerEnabled);
    }

    [Fact]
    public void SERVER_COMMAND_CommandOnlyEnabled()
    {
        Assert.True(ServiceMode.SERVER_COMMAND.CommandEnabled);
        Assert.False(ServiceMode.SERVER_COMMAND.QueryEnabled);
        Assert.False(ServiceMode.SERVER_COMMAND.WorkerEnabled);
    }

    [Fact]
    public void SERVER_QUERY_QueryOnlyEnabled()
    {
        Assert.True(ServiceMode.SERVER_QUERY.QueryEnabled);
        Assert.False(ServiceMode.SERVER_QUERY.CommandEnabled);
        Assert.False(ServiceMode.SERVER_QUERY.WorkerEnabled);
    }

    [Fact]
    public void WORKER_HasWorkerEnabled()
    {
        Assert.True(ServiceMode.WORKER.WorkerEnabled);
        Assert.False(ServiceMode.WORKER.ServerEnabled);
    }

    [Fact]
    public void HYBRID_HasAllEnabled()
    {
        Assert.True(ServiceMode.HYBRID.WorkerEnabled);
        Assert.True(ServiceMode.HYBRID.QueryEnabled);
        Assert.True(ServiceMode.HYBRID.CommandEnabled);
    }

    [Fact]
    public void UNKNOWN_IsNotRunnable()
    {
        Assert.False(ServiceMode.UNKNOWN.Runnable);
    }

    // ── Runnable ──────────────────────────────────────────────────────────

    [Theory]
    [InlineData(nameof(ServiceMode.SERVER))]
    [InlineData(nameof(ServiceMode.SERVER_COMMAND))]
    [InlineData(nameof(ServiceMode.SERVER_QUERY))]
    [InlineData(nameof(ServiceMode.WORKER))]
    [InlineData(nameof(ServiceMode.HYBRID))]
    public void Find_KnownKey_ReturnsRunnableMode(string key)
    {
        Assert.True(ServiceMode.Find(key).Runnable);
    }

    // ── Find ──────────────────────────────────────────────────────────────

    [Fact]
    public void Find_UnknownKey_ReturnsUNKNOWN()
    {
        Assert.Same(ServiceMode.UNKNOWN, ServiceMode.Find("DOES_NOT_EXIST"));
    }

    [Fact]
    public void Find_NullKey_ReturnsUNKNOWN()
    {
        Assert.Same(ServiceMode.UNKNOWN, ServiceMode.Find(null));
    }
}
