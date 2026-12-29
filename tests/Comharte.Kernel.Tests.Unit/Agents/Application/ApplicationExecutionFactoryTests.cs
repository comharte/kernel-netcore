using Comharte.Kernel.Components.Cache;
using Comharte.Kernel.Components.Time;

namespace Comharte.Kernel.Tests.Unit.Application;

public class ApplicationExecutionFactoryTests
{
    private static IServiceProvider BuildProvider()
    {
        var consumer = new StubOptionsConsumer();
        consumer.Add<ApplicationRegistration.Options>(o => o.AddApplicationAssembly<ApplicationExecutionFactoryTests>());
        return new ServiceCollection()
            .AddScoped<IDistributedCache, NullDistributedCache>()
            .AddApplication(consumer)
            .AddLogging()
            .AddScoped<ITimeService, NullTimeService>()
            .BuildServiceProvider();
    }

    [Fact]
    public void Create_QueryWithResult_ReturnsRequestExecution()
    {
        using var scope = BuildProvider().CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<IApplicationExecutionFactory>();

        var execution = factory.Create<TestQuery, TestQueryResult>(new TestQuery());

        Assert.NotNull(execution);
    }

    [Fact]
    public void Create_VoidRequest_ReturnsRequestVoidExecution()
    {
        using var scope = BuildProvider().CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<IApplicationExecutionFactory>();

        var execution = factory.Create(new TestCommand(), isExecutionRequired: true);

        Assert.NotNull(execution);
    }

    [Fact]
    public void Create_ByTypeNameAndPayload_ReturnsRequestVoidExecution()
    {
        using var scope = BuildProvider().CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<IApplicationExecutionFactory>();
        var key = typeof(TestCommand).FullName!;
        var payload = BinaryData.FromObjectAsJson(new TestCommand());

        var execution = factory.Create(key, payload, isExecutionRequired: true);

        Assert.NotNull(execution);
    }

    [Fact]
    public void Create_ByEventTypeName_ResolvesNotificationHandler()
    {
        using var scope = BuildProvider().CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<IApplicationExecutionFactory>();
        var key = typeof(TestEvent).FullName!;
        var payload = BinaryData.FromObjectAsJson(new TestNotification());

        var execution = factory.Create(key, payload, isExecutionRequired: true);

        Assert.NotNull(execution);
        Assert.True(execution.HandlerFound);
    }

    [Fact]
    public void Create_UnknownTypeKey_ThrowsNotFoundException()
    {
        using var scope = BuildProvider().CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<IApplicationExecutionFactory>();

        Assert.Throws<NotFoundException>(() =>
            factory.Create("Unknown.Type", BinaryData.FromString("{}"), isExecutionRequired: true));
    }

    [Fact]
    public void Create_VoidRequest_NoHandler_IsExecutionRequired_False_ReturnsEmptyExecution()
    {
        using var scope = BuildProvider().CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<IApplicationExecutionFactory>();

        var execution = factory.Create(new UnhandledCommand(), isExecutionRequired: false);

        Assert.NotNull(execution);
    }

    [Fact]
    public void Create_VoidRequest_NoHandler_IsExecutionRequired_True_ThrowsNotFoundException()
    {
        using var scope = BuildProvider().CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<IApplicationExecutionFactory>();

        Assert.Throws<NotFoundException>(() =>
            factory.Create(new UnhandledCommand(), isExecutionRequired: true));
    }

    [Fact]
    public void Create_ByTypeNameAndPayload_NoHandler_IsExecutionRequired_False_ReturnsEmptyExecution()
    {
        using var scope = BuildProvider().CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<IApplicationExecutionFactory>();

        var execution = factory.Create("Unknown.Type", BinaryData.FromString("{}"), isExecutionRequired: false);

        Assert.NotNull(execution);
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    public record TestQuery : IQuery<TestQueryResult>;
    public record TestQueryResult : IQueryResult;
    public record TestCommand : ICommand;
    public record UnhandledCommand : ICommand;
    public record TestEvent : IEvent;
    public record TestNotification : TestEvent, INotification;

    public class TestQueryHandler : IQueryHandler<TestQuery, TestQueryResult>
    {
        public Task<TestQueryResult> HandleAsync(TestQuery request, CancellationToken cancellationToken)
            => Task.FromResult(new TestQueryResult());
    }

    public class TestCommandHandler : ICommandHandler<TestCommand>
    {
        public Task HandleAsync(TestCommand request, CancellationToken cancellationToken)
            => Task.CompletedTask;
    }

    public class TestNotificationHandler : INotificationHandler<TestNotification>
    {
        public Task HandleAsync(TestNotification request, CancellationToken cancellationToken)
            => Task.CompletedTask;
    }

    private sealed class NullTimeService : ITimeService
    {
        public DateTime SystemDate() => DateTime.UtcNow;
        public DateTimeOffset SystemDateOffset() => DateTimeOffset.UtcNow;
    }

    private sealed class NullDistributedCache : IDistributedCache
    {
        public Task<TValue?> GetAsync<TValue>(string key, CancellationToken cancellationToken = default) => Task.FromResult(default(TValue));
        public Task SetAsync<TValue>(string key, TValue value, TimeSpan? absoluteExpiration = null, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<TValue> GetOrCreateAsync<TValue>(string key, Func<Task<TValue>> factory, TimeSpan? absoluteExpiration = null, CancellationToken cancellationToken = default) => factory();
        public Task RemoveAsync(string key, CancellationToken cancellationToken = default) => Task.CompletedTask;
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
