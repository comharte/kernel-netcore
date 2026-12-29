using Comharte.Kernel.Modules;

namespace Comharte.Kernel.Tests.Unit;

public class ServiceRunnerModuleTests
{
    private static ServiceRegistrationContext MakeContext()
        => new(ServiceMode.WORKER, Microsoft.Extensions.Logging.Abstractions.NullLogger.Instance);

    // ── Default behaviour ─────────────────────────────────────────────────

    [Fact]
    public void IsCompatibleWith_DefaultModule_AlwaysTrue()
    {
        var module = new ServiceRunnerModule();
        foreach (var mode in new[] { ServiceMode.SERVER, ServiceMode.WORKER, ServiceMode.HYBRID, ServiceMode.UNKNOWN })
            Assert.True(module.IsCompatibleWith(mode));
    }

    [Fact]
    public async Task ConfigureHost_Default_ReturnsCompletedTask()
    {
        var module = new ServiceRunnerModule();
        var task = module.ConfigureHost(null!, MakeContext());
        Assert.True(task.IsCompletedSuccessfully);
        await task;
    }

    [Fact]
    public void ConfigureRegistrationOptionsBuilders_Default_DoesNotThrow()
    {
        var module = new ServiceRunnerModule();
        var ex = Record.Exception(() => module.ConfigureRegistrationOptionsBuilders(MakeContext(), null!));
        Assert.Null(ex);
    }

    [Fact]
    public void RegisterServices_Default_DoesNotThrow()
    {
        var module = new ServiceRunnerModule();
        var ex = Record.Exception(() => module.RegisterServices(null!, null!, MakeContext()));
        Assert.Null(ex);
    }

    // ── Override ──────────────────────────────────────────────────────────

    [Fact]
    public void IsCompatibleWith_CanBeOverridden()
    {
        var module = new WorkerOnlyModule();
        Assert.True(module.IsCompatibleWith(ServiceMode.WORKER));
        Assert.False(module.IsCompatibleWith(ServiceMode.SERVER));
    }

    // ── Interface contracts ───────────────────────────────────────────────

    [Fact]
    public void ServiceRunnerModule_ImplementsIServiceRunnerModule()
    {
        Assert.IsAssignableFrom<IServiceRunnerModule>(new ServiceRunnerModule());
    }

    private sealed class WorkerOnlyModule : ServiceRunnerModule
    {
        public override bool IsCompatibleWith(ServiceMode mode) => mode.WorkerEnabled && !mode.ServerEnabled;
    }
}
