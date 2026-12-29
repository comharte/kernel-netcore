using Comharte.Kernel.Hosting.Messaging.AzureServiceBus;
using Comharte.Kernel.Modules;
using Comharte.Kernel.Modules.BuiltIn;

namespace Comharte.Kernel.Tests.Unit.Modules.BuiltIn;

public class BuiltInModulesTests
{
    // ── ComponentsModule — compatibility ──────────────────────────────────

    [Theory]
    [InlineData(nameof(ServiceMode.SERVER))]
    [InlineData(nameof(ServiceMode.SERVER_COMMAND))]
    [InlineData(nameof(ServiceMode.SERVER_QUERY))]
    [InlineData(nameof(ServiceMode.WORKER))]
    [InlineData(nameof(ServiceMode.HYBRID))]
    public void ComponentsModule_IsCompatibleWith_AllRunnableModes(string modeName)
        => Assert.True(new ComponentsModule().IsCompatibleWith(ServiceMode.Find(modeName)));

    // ── KernelModule — compatibility ──────────────────────────────────────

    [Theory]
    [InlineData(nameof(ServiceMode.SERVER))]
    [InlineData(nameof(ServiceMode.SERVER_COMMAND))]
    [InlineData(nameof(ServiceMode.SERVER_QUERY))]
    [InlineData(nameof(ServiceMode.WORKER))]
    [InlineData(nameof(ServiceMode.HYBRID))]
    public void KernelModule_IsCompatibleWith_AllRunnableModes(string modeName)
        => Assert.True(new KernelModule().IsCompatibleWith(ServiceMode.Find(modeName)));

    // ── KernelServerModule — compatibility ────────────────────────────────

    [Theory]
    [InlineData(nameof(ServiceMode.SERVER), true)]
    [InlineData(nameof(ServiceMode.SERVER_COMMAND), true)]
    [InlineData(nameof(ServiceMode.SERVER_QUERY), true)]
    [InlineData(nameof(ServiceMode.HYBRID), true)]
    [InlineData(nameof(ServiceMode.WORKER), false)]
    public void KernelServerModule_IsCompatibleWith_OnlyServerModes(string modeName, bool expected)
        => Assert.Equal(expected, new KernelServerModule().IsCompatibleWith(ServiceMode.Find(modeName)));

    // ── KernelWorkerModule — compatibility ────────────────────────────────

    [Theory]
    [InlineData(nameof(ServiceMode.WORKER), true)]
    [InlineData(nameof(ServiceMode.HYBRID), true)]
    [InlineData(nameof(ServiceMode.SERVER), false)]
    [InlineData(nameof(ServiceMode.SERVER_COMMAND), false)]
    [InlineData(nameof(ServiceMode.SERVER_QUERY), false)]
    public void KernelWorkerModule_IsCompatibleWith_OnlyWorkerModes(string modeName, bool expected)
        => Assert.Equal(expected, new KernelWorkerModule().IsCompatibleWith(ServiceMode.Find(modeName)));

    // ── Interface contracts ───────────────────────────────────────────────

    [Fact]
    public void ComponentsModule_ImplementsIServiceRunnerModule()
        => Assert.IsAssignableFrom<IServiceRunnerModule>(new ComponentsModule());

    [Fact]
    public void KernelModule_ImplementsIServiceRunnerModule()
        => Assert.IsAssignableFrom<IServiceRunnerModule>(new KernelModule());

    [Fact]
    public void KernelServerModule_ImplementsIServiceRunnerModule()
        => Assert.IsAssignableFrom<IServiceRunnerModule>(new KernelServerModule());

    [Fact]
    public void KernelWorkerModule_ImplementsIServiceRunnerModule()
        => Assert.IsAssignableFrom<IServiceRunnerModule>(new KernelWorkerModule());

    // ── HostingRegistration.AddMessaging ─────────────────────────────────

    [Fact]
    public void AddMessaging_RegistersIAzureServiceBusProcessorMessageHandler()
    {
        var sp = new ServiceCollection()
            .AddSingleton<IApplicationWorker, NullApplicationWorker>()
            .AddMessaging()
            .BuildServiceProvider();

        Assert.NotNull(sp.GetRequiredService<IAzureServiceBusProcessorMessageHandler>());
    }

    [Fact]
    public void AddMessaging_RegistersAsSingleton()
    {
        var sp = new ServiceCollection()
            .AddSingleton<IApplicationWorker, NullApplicationWorker>()
            .AddMessaging()
            .BuildServiceProvider();

        var a = sp.GetRequiredService<IAzureServiceBusProcessorMessageHandler>();
        var b = sp.GetRequiredService<IAzureServiceBusProcessorMessageHandler>();
        Assert.Same(a, b);
    }

    // ── Stubs ─────────────────────────────────────────────────────────────

    private sealed class NullApplicationWorker : IApplicationWorker
    {
        public Task<TResponse> ProcessAsync<TRequest, TResponse>(TRequest request, Func<IApplicationContextBuilder, ApplicationContext> buildContext, CancellationToken cancellationToken)
            where TRequest : IRequest<TResponse>
            where TResponse : IRequestResult
            => throw new NotImplementedException();

        public Task<EmptyResult> ProcessAsync<TRequest>(TRequest request, Func<IApplicationContextBuilder, ApplicationContext> buildContext, CancellationToken cancellationToken)
            where TRequest : IRequest
            => throw new NotImplementedException();

        public Task<EmptyResult> ProcessAsync(string requestType, BinaryData payload, Func<IApplicationContextBuilder, ApplicationContext> buildContext, CancellationToken cancellationToken)
            => throw new NotImplementedException();
    }
}
