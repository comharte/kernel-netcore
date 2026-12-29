using Comharte.Kernel.Components.Cache;
using Comharte.Kernel.Components.Time;
using Comharte.Kernel.Application.Worker;

namespace Comharte.Kernel.Tests.Unit.Application;

public class ApplicationRegistrationTests
{
    // Build with all external dependencies stubbed so scoped services can be resolved.
    private static IServiceProvider Build(
        Action<ApplicationRegistration.Options>? opts = null,
        Action<IdempotencyOptions>? idempotencyOpts = null)
    {
        var consumer = new StubOptionsConsumer();
        if (opts != null) consumer.Add(opts);
        if (idempotencyOpts != null) consumer.Add(idempotencyOpts);
        return new ServiceCollection()
            .AddScoped<IDistributedCache, NullDistributedCache>()
            .AddApplication(consumer)
            .AddLogging()
            .AddScoped<ITimeService, NullTimeService>()
            .AddScoped<IStorageGateway, NullStorageGateway>()
            .AddScoped<IEntityTracker, NullEntityTracker>()
            .AddScoped<IExecutionMetadataProvider, NullExecutionMetadataProvider>()
            .AddScoped<IExecutionMetadata>(sp => sp.GetRequiredService<IExecutionMetadataProvider>().GetCurrent())
            .AddScoped<IEventService, NullMessagingService>()
            .AddScoped<IIdentityProvider, NullIdentityProvider>()
            .AddScoped<IIdentity>(sp => sp.GetRequiredService<IIdentityProvider>().GetIdentity())
            .BuildServiceProvider();
    }

    // ── Core services ─────────────────────────────────────────────────────

    [Fact]
    public void AddApplication_RegistersIApplication()
    {
        var sp = Build();
        using var scope = sp.CreateScope();
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IApplication>());
    }

    [Fact]
    public void AddApplication_RegistersIApplicationExecutionFactory()
    {
        var sp = Build();
        using var scope = sp.CreateScope();
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IApplicationExecutionFactory>());
    }

    [Fact]
    public void AddApplication_CalledTwice_ThrowsConfigurationException()
    {
        var services = new ServiceCollection();
        services.AddScoped<IDistributedCache, NullDistributedCache>();
        services.AddApplication(new StubOptionsConsumer());
        Assert.Throws<ConfigurationException>(() => services.AddApplication(new StubOptionsConsumer()));
    }

    // ── Orchestrators ─────────────────────────────────────────────────────

    [Fact]
    public void AddApplication_RegistersITransactionOrchestrator()
    {
        var sp = Build();
        using var scope = sp.CreateScope();
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<ITransactionOrchestrator>());
    }

    [Fact]
    public void AddApplication_RegistersIAuditOrchestrator()
    {
        var sp = Build();
        using var scope = sp.CreateScope();
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IAuditOrchestrator>());
    }

    [Fact]
    public void AddApplication_RegistersIMessagingOrchestrator()
    {
        var sp = Build();
        using var scope = sp.CreateScope();
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IEventsOrchestrator>());
    }

    [Fact]
    public void AddApplication_RegistersIIdempotencyOrchestrator()
    {
        var sp = Build();
        using var scope = sp.CreateScope();
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IIdempotencyOrchestrator>());
    }

    [Fact]
    public void AddApplication_RegistersIApplicationOrchestrators()
    {
        var sp = Build();
        using var scope = sp.CreateScope();
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IApplicationOrchestrators>());
    }

    [Fact]
    public void AddApplication_RegistersIdempotencyOptionsAsSingleton()
    {
        var sp = Build();
        var a = sp.GetRequiredService<IdempotencyOptions>();
        var b = sp.GetRequiredService<IdempotencyOptions>();
        Assert.Same(a, b);
    }

    [Fact]
    public void AddApplication_RegistersIApplicationWorkerAsSingleton()
    {
        var sp = Build();
        var a = sp.GetRequiredService<IApplicationWorker>();
        var b = sp.GetRequiredService<IApplicationWorker>();
        Assert.Same(a, b);
    }


    [Fact]
    public void AddApplication_RegistersIApplicationEventStoreConsumer()
    {
        var sp = Build();
        using var scope = sp.CreateScope();
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IApplicationEventStoreConsumer>());
    }

    [Fact]
    public void AddApplication_RegistersIApplicationEventStoreProducer()
    {
        var sp = Build();
        using var scope = sp.CreateScope();
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IApplicationEventStoreProducer>());
    }

    [Fact]
    public void AddApplication_ConsumerAndProducer_AreSameInstance()
    {
        var sp = Build();
        using var scope = sp.CreateScope();
        var consumer = scope.ServiceProvider.GetRequiredService<IApplicationEventStoreConsumer>();
        var producer = scope.ServiceProvider.GetRequiredService<IApplicationEventStoreProducer>();
        Assert.Same(consumer, producer);
    }

    [Fact]
    public void AddApplication_RegistersIApplicationAuditContextProvider()
    {
        var sp = Build();
        using var scope = sp.CreateScope();
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IApplicationAuditContextProvider>());
    }

    [Fact]
    public void AddApplication_IApplicationAuditContext_ResolvesAfterContextIsSet()
    {
        var sp = Build();
        using var scope = sp.CreateScope();
        var provider = scope.ServiceProvider.GetRequiredService<IApplicationAuditContextProvider>();
        var expected = new ApplicationAuditContext(Guid.NewGuid().ToString(), DateTime.UtcNow);
        provider.SetCurrent(expected);
        var context = scope.ServiceProvider.GetRequiredService<IApplicationAuditContext>();
        Assert.Same(expected, context);
    }

    // ── IdempotencyOptions configuration ──────────────────────────────────

    [Fact]
    public void AddApplication_ConfigureIdempotencyOptions_AppliesDefaultDuration()
    {
        var sp = Build(idempotencyOpts: io => io.SetDefaultCacheDuration(TimeSpan.FromHours(2)));
        var options = sp.GetRequiredService<IdempotencyOptions>();
        Assert.Equal(TimeSpan.FromHours(2), options.DefaultCacheDuration);
    }

    // ── Options ───────────────────────────────────────────────────────────

    [Fact]
    public void Options_AddHandlersFromAssembly_AddsAssembly()
    {
        var opts = new ApplicationRegistration.Options(null);
        opts.AddApplicationAssembly(typeof(ApplicationRegistrationTests).Assembly);
        Assert.Contains(typeof(ApplicationRegistrationTests).Assembly, opts.ApplicationAssemblies);
    }

    [Fact]
    public void Options_AddHandlersFromAssemblyGeneric_AddsAssembly()
    {
        var opts = new ApplicationRegistration.Options(null);
        opts.AddApplicationAssembly<ApplicationRegistrationTests>();
        Assert.Contains(typeof(ApplicationRegistrationTests).Assembly, opts.ApplicationAssemblies);
    }

    // ── Handler auto-registration ─────────────────────────────────────────

    [Fact]
    public void AddApplication_WithAssembly_RegistersQueryHandler()
    {
        var sp = Build(o => o.AddApplicationAssembly<ApplicationRegistrationTests>());
        using var scope = sp.CreateScope();
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IRequestHandler<TestQuery, TestQueryResult>>());
    }

    [Fact]
    public void AddApplication_WithAssembly_RegistersCommandHandler()
    {
        var sp = Build(o => o.AddApplicationAssembly<ApplicationRegistrationTests>());
        using var scope = sp.CreateScope();
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IRequestHandler<TestCommand>>());
    }

    [Fact]
    public void AddApplication_WithAssembly_RegistersRequestExecution()
    {
        var sp = Build(o => o.AddApplicationAssembly<ApplicationRegistrationTests>());
        using var scope = sp.CreateScope();
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IRequestExecution<TestQuery, TestQueryResult>>());
    }

    [Fact]
    public void AddApplication_WithAssembly_RegistersKeyedRequestVoidExecution()
    {
        var sp = Build(o => o.AddApplicationAssembly<ApplicationRegistrationTests>());
        using var scope = sp.CreateScope();
        var key = typeof(TestCommand).FullName!;
        Assert.NotNull(scope.ServiceProvider.GetRequiredKeyedService<IRequestVoidExecution>(key));
    }

    [Fact]
    public void AddApplication_WithAssembly_RegistersAuthorization()
    {
        var sp = Build(o => o.AddApplicationAssembly<ApplicationRegistrationTests>());
        using var scope = sp.CreateScope();
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IRequestAuthorization<TestQuery>>());
    }

    [Fact]
    public void AddApplication_WithAssembly_RegistersValidator()
    {
        var sp = Build(o => o.AddApplicationAssembly<ApplicationRegistrationTests>());
        using var scope = sp.CreateScope();
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IRequestValidator<TestQuery>>());
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    public record TestQuery : IQuery<TestQueryResult>;
    public record TestQueryResult : IQueryResult;
    public record TestCommand : ICommand;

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

    public class TestQueryAuthorization : IQueryAuthorization<TestQuery>
    {
        public Task<IExecutionResultWithFailures<string>> AuthorizeAsync(TestQuery request, CancellationToken cancellationToken)
            => Task.FromResult<IExecutionResultWithFailures<string>>(ExecutionResultWithFailures<string>.Success());
    }

    public class TestQueryValidator : IQueryValidator<TestQuery>
    {
        public Task<IExecutionResultWithFailures<string>> ValidateAsync(TestQuery request, CancellationToken cancellationToken)
            => Task.FromResult<IExecutionResultWithFailures<string>>(ExecutionResultWithFailures<string>.Success());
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

    // ── Null infrastructure stubs ─────────────────────────────────────────

    private sealed class NullStorageGateway : IStorageGateway
    {
        public Task<Guid> OpenTransactionAsync(CancellationToken cancellationToken) => Task.FromResult(Guid.NewGuid());
        public Task<bool> TryCommitTransactionAsync(Guid transactionKey, bool withRollbackOnFailure, CancellationToken cancellationToken) => Task.FromResult(true);
        public Task RollbackTransactionAsync(Guid transactionKey, CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class NullEntityTracker : IEntityTracker
    {
        public void TrackEntity(object entity) { }
        public IEnumerable<object> GetCreatedEntities() => [];
        public IEnumerable<object> GetModifiedEntities() => [];
        public IEnumerable<object> GetDeletedEntities() => [];
        public IEnumerable<T> GetTrackedEntities<T>() where T : class => [];
    }

    private sealed class NullDistributedCache : IDistributedCache
    {
        public Task<TValue?> GetAsync<TValue>(string key, CancellationToken cancellationToken = default) => Task.FromResult(default(TValue));
        public Task SetAsync<TValue>(string key, TValue value, TimeSpan? absoluteExpiration = null, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<TValue> GetOrCreateAsync<TValue>(string key, Func<Task<TValue>> factory, TimeSpan? absoluteExpiration = null, CancellationToken cancellationToken = default) => factory();
        public Task RemoveAsync(string key, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private sealed class NullExecutionMetadataProvider : IExecutionMetadataProvider
    {
        private readonly NullExecutionMetadata _metadata = new();
        public IExecutionMetadata Initialize(ExecutionMetadataInitializationRequest request) => _metadata;
        public IExecutionMetadata GetCurrent() => _metadata;
        public void ThrowIfNotInitialized() { }

        private sealed class NullExecutionMetadata : IExecutionMetadata
        {
            public string RequestId => Guid.NewGuid().ToString();
            public string CorrelationId => string.Empty;
            public string CausationId => string.Empty;
            public string Protocol => string.Empty;
            public string RequestType => string.Empty;

            private readonly Dictionary<string, StringValues> _empty = [];
            public StringValues this[string key] => _empty[key];
            public IEnumerable<string> Keys => _empty.Keys;
            public IEnumerable<StringValues> Values => _empty.Values;
            public int Count => _empty.Count;
            public bool ContainsKey(string key) => false;
            public bool TryGetValue(string key, [System.Diagnostics.CodeAnalysis.MaybeNullWhen(false)] out StringValues value) => _empty.TryGetValue(key, out value);
            public IEnumerator<KeyValuePair<string, StringValues>> GetEnumerator() => _empty.GetEnumerator();
            IEnumerator IEnumerable.GetEnumerator() => _empty.GetEnumerator();
        }
    }

    private sealed class NullIdentityProvider : IIdentityProvider
    {
        public IIdentity GetIdentity() => Identity.SYSTEM;
        public void Authenticate(ClaimsPrincipal claimsPrincipal) { }
        public bool TryAuthenticate(ClaimsPrincipal claimsPrincipal) => true;
        public IIdentity AuthenticateSystem() => Identity.SYSTEM;
        public IIdentity AuthenticateAnonymous() => Identity.ANONYMOUS;
        public void ThrowIfNotConfigured() { }
    }

    private sealed class NullMessagingService : IEventService
    {
        public Task SaveEventsAsync(Queue<object> events, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task PublishAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class NullTimeService : ITimeService
    {
        public DateTime SystemDate() => DateTime.UtcNow;
        public DateTimeOffset SystemDateOffset() => DateTimeOffset.UtcNow;
    }
}
