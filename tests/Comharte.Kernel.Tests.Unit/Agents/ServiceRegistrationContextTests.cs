namespace Comharte.Kernel.Tests.Unit;

public class ServiceRegistrationContextTests
{
    private static ServiceRegistrationContext Make(ServiceMode? mode = null)
        => new(mode ?? ServiceMode.WORKER, Microsoft.Extensions.Logging.Abstractions.NullLogger.Instance);

    // ── Properties ────────────────────────────────────────────────────────

    [Fact]
    public void Mode_ReturnsValuePassedToConstructor()
    {
        var ctx = Make(ServiceMode.SERVER);
        Assert.Same(ServiceMode.SERVER, ctx.Mode);
    }

    [Fact]
    public void DiagnosticLogger_ReturnsValuePassedToConstructor()
    {
        var logger = Microsoft.Extensions.Logging.Abstractions.NullLogger.Instance;
        var ctx = new ServiceRegistrationContext(ServiceMode.WORKER, logger);
        Assert.Same(logger, ctx.DiagnosticLogger);
    }

    // ── IServiceRegistrationOptionsConsumer — empty ───────────────────────

    [Fact]
    public void GetOptionsBuilder_NoBuilderRegistered_ReturnsNull()
    {
        Assert.Null(Make().GetOptionsBuilder<TestOptions>());
    }

    // ── IServiceRegistrationOptionsProducer ───────────────────────────────

    [Fact]
    public void AddOptionsBuilder_ThenGet_ReturnsBuilder()
    {
        var ctx = Make();
        ctx.AddOptionsBuilder<TestOptions>(o => o.Value = 1);
        Assert.NotNull(ctx.GetOptionsBuilder<TestOptions>());
    }

    [Fact]
    public void AddOptionsBuilder_AppliesBuilderToOptions()
    {
        var ctx = Make();
        ctx.AddOptionsBuilder<TestOptions>(o => o.Value = 42);
        var opts = new TestOptions();
        ctx.GetOptionsBuilder<TestOptions>()!(opts);
        Assert.Equal(42, opts.Value);
    }

    [Fact]
    public void AddOptionsBuilder_CalledTwice_ChainsBuilders()
    {
        var ctx = Make();
        ctx.AddOptionsBuilder<TestOptions>(o => o.Value += 1);
        ctx.AddOptionsBuilder<TestOptions>(o => o.Value += 10);
        var opts = new TestOptions();
        ctx.GetOptionsBuilder<TestOptions>()!(opts);
        Assert.Equal(11, opts.Value);
    }

    [Fact]
    public void AddOptionsBuilder_ReturnsProducerForChaining()
    {
        var ctx = Make();
        var result = ctx.AddOptionsBuilder<TestOptions>(_ => { });
        Assert.IsAssignableFrom<IServiceRegistrationOptionsRegistry>(result);
    }

    // ── Interface contracts ───────────────────────────────────────────────

    [Fact]
    public void Context_ImplementsProducerInterface()
    {
        Assert.IsAssignableFrom<IServiceRegistrationOptionsRegistry>(Make());
    }

    [Fact]
    public void Context_ImplementsConsumerInterface()
    {
        Assert.IsAssignableFrom<IServiceRegistrationOptions>(Make());
    }

    private sealed class TestOptions { public int Value { get; set; } }
}
