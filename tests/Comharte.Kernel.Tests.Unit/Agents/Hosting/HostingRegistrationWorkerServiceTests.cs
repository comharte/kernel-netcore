namespace Comharte.Kernel.Tests.Unit.Hosting;

public class HostingRegistrationWorkerServiceTests
{
    private static IServiceProvider Build(Action<HostingRegistration.Options>? opts = null)
    {
        var consumer = new StubOptionsConsumer();
        if (opts != null) consumer.Add(opts);
        return new ServiceCollection()
            .AddSingleton<IApplicationWorker, NullApplicationWorker>()
            .AddLogging()
            .AddWorkerServices(consumer)
            .BuildServiceProvider();
    }

    // ── Assembly scanning ─────────────────────────────────────────────────

    [Fact]
    public void AddWorkerServices_WithAssembly_RegistersConcreteWorkerType()
    {
        var sp = Build(o => o.AddHostingAssembly<HostingRegistrationWorkerServiceTests>());

        Assert.NotNull(sp.GetRequiredService<StubWorkerService>());
    }

    [Fact]
    public void AddWorkerServices_WithAssembly_RegistersIHostedService()
    {
        var sp = Build(o => o.AddHostingAssembly<HostingRegistrationWorkerServiceTests>());

        var hostedServices = sp.GetServices<IHostedService>();
        Assert.Contains(hostedServices, s => s is StubWorkerService);
    }

    [Fact]
    public void AddWorkerServices_ConcreteTypeAndIHostedService_AreSameInstance()
    {
        var sp = Build(o => o.AddHostingAssembly<HostingRegistrationWorkerServiceTests>());

        var concrete = sp.GetRequiredService<StubWorkerService>();
        var hosted = sp.GetServices<IHostedService>().OfType<StubWorkerService>().Single();

        Assert.Same(concrete, hosted);
    }

    [Fact]
    public void AddWorkerServices_WithoutAssembly_RegistersNoWorkers()
    {
        var sp = Build();

        var hostedServices = sp.GetServices<IHostedService>();
        Assert.Empty(hostedServices);
    }

    [Fact]
    public void AddWorkerServices_AbstractWorkerType_NotRegistered()
    {
        var sp = Build(o => o.AddHostingAssembly<HostingRegistrationWorkerServiceTests>());

        var hostedServices = sp.GetServices<IHostedService>();
        Assert.DoesNotContain(hostedServices, s => s.GetType() == typeof(WorkerService));
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    public sealed class StubWorkerService(IApplicationWorker applicationWorker, ILogger<WorkerService> logger)
        : WorkerService(applicationWorker, logger)
    {
        protected override IWorkerServiceScheduler Scheduler
            => new FibonacciBackoffWorkerServiceScheduler(TimeSpan.FromSeconds(1));

        protected override Task ExecuteTaskAsync(CancellationToken cancellationToken)
            => Task.CompletedTask;
    }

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

    private sealed class StubOptionsConsumer : IServiceRegistrationOptions
    {
        private readonly Dictionary<Type, object> _builders = [];
        public ILogger DiagnosticLogger => NullLogger.Instance;
        public void Add<TOptions>(Action<TOptions> builder) where TOptions : class
            => _builders[typeof(TOptions)] = builder;
        public Action<TOptions>? GetOptionsBuilder<TOptions>() where TOptions : class
            => _builders.TryGetValue(typeof(TOptions), out var b) ? (Action<TOptions>)b : null;
    }
}
