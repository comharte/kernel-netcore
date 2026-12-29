using Comharte.Kernel.Components.Azure.BlobStorage;
using ComponentsEntityTracker = Comharte.Kernel.Components.Repository.EntityTracker.IEntityTracker;
using ComponentsGateway = Comharte.Kernel.Components.Repository.StorageGateway.IStorageGateway;
using KernelEntityTracker = Comharte.Kernel.Application.Services.IEntityTracker;
using KernelGateway = Comharte.Kernel.Application.Services.IStorageGateway;

namespace Comharte.Kernel.Tests.Unit.Infrastructure;

public class InfrastructureRegistrationTests
{
    private static StubOptionsConsumer BuildConsumer(EventServiceMode mode = EventServiceMode.SERVER)
    {
        var consumer = new StubOptionsConsumer();
        consumer.Add<EventServiceOptions>(o => o.ServiceMode = mode);
        return consumer;
    }

    private static IServiceProvider Build(EventServiceMode mode = EventServiceMode.SERVER)
        => new ServiceCollection()
            .AddLogging()
            .AddScoped<ComponentsEntityTracker, NullComponentsEntityTracker>()
            .AddScoped<ComponentsGateway, NullComponentsGateway>()
            .AddSingleton<IEventOutboxRepositoryFactory, NullOutboxRepositoryFactory>()
            .AddScoped<IEventOutboxRepository, NullOutboxRepository>()
            .AddScoped<IExecutionMetadataProvider, NullExecutionMetadataProvider>()
            .AddScoped<IIdentityProvider, NullIdentityProvider>()
            .AddSingleton<IAzureServiceBusSenderFactory, NullSenderFactory>()
            .AddSingleton<IAzureBlobStorage, NullBlobStorage>()
            .AddInfrastructure(BuildConsumer(mode))
            .BuildServiceProvider();

    [Fact]
    public void AddInfrastructure_RegistersIEntityTracker()
    {
        var sp = Build();
        using var scope = sp.CreateScope();
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<KernelEntityTracker>());
    }

    [Fact]
    public void AddInfrastructure_RegistersIStorageGateway()
    {
        var sp = Build();
        using var scope = sp.CreateScope();
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<KernelGateway>());
    }

    [Fact]
    public void AddInfrastructure_CalledTwice_ThrowsConfigurationException()
    {
        var consumer = BuildConsumer();
        var services = new ServiceCollection()
            .AddLogging()
            .AddScoped<ComponentsEntityTracker, NullComponentsEntityTracker>()
            .AddScoped<ComponentsGateway, NullComponentsGateway>()
            .AddSingleton<IEventOutboxRepositoryFactory, NullOutboxRepositoryFactory>()
            .AddSingleton<IAzureServiceBusSenderFactory, NullSenderFactory>()
            .AddSingleton<IAzureBlobStorage, NullBlobStorage>()
            .AddInfrastructure(consumer);
        Assert.Throws<ConfigurationException>(() => services.AddInfrastructure(consumer));
    }

    [Fact]
    public void AddInfrastructure_IEntityTracker_DelegatesToComponentsTracker()
    {
        var stub = new NullComponentsEntityTracker();
        var sp = new ServiceCollection()
            .AddLogging()
            .AddScoped<ComponentsEntityTracker>(_ => stub)
            .AddScoped<ComponentsGateway, NullComponentsGateway>()
            .AddSingleton<IEventOutboxRepositoryFactory, NullOutboxRepositoryFactory>()
            .AddScoped<IEventOutboxRepository, NullOutboxRepository>()
            .AddScoped<IExecutionMetadataProvider, NullExecutionMetadataProvider>()
            .AddScoped<IIdentityProvider, NullIdentityProvider>()
            .AddSingleton<IAzureServiceBusSenderFactory, NullSenderFactory>()
            .AddSingleton<IAzureBlobStorage, NullBlobStorage>()
            .AddInfrastructure(BuildConsumer())
            .BuildServiceProvider();

        using var scope = sp.CreateScope();
        var tracker = scope.ServiceProvider.GetRequiredService<KernelEntityTracker>();

        tracker.TrackEntity(new object());

        Assert.True(stub.TrackEntityCalled);
    }

    // ── AddInfrastructure (files) ─────────────────────────────────────────

    [Fact]
    public void AddInfrastructure_RegistersIFiles()
    {
        var sp = Build();
        Assert.NotNull(sp.GetRequiredService<IFiles>());
    }

    [Fact]
    public void AddInfrastructure_MissingIAzureBlobStorage_ThrowsConfigurationException()
    {
        var consumer = BuildConsumer();
        var services = new ServiceCollection()
            .AddLogging()
            .AddScoped<ComponentsEntityTracker, NullComponentsEntityTracker>()
            .AddScoped<ComponentsGateway, NullComponentsGateway>()
            .AddSingleton<IEventOutboxRepositoryFactory, NullOutboxRepositoryFactory>()
            .AddSingleton<IAzureServiceBusSenderFactory, NullSenderFactory>();

        Assert.Throws<ConfigurationException>(() => services.AddInfrastructure(consumer));
    }

    // ── AddInfrastructure (event service) ─────────────────────────────────

    [Fact]
    public void AddInfrastructure_RegistersIEventService()
    {
        var sp = Build();
        using var scope = sp.CreateScope();
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IEventService>());
    }

    [Fact]
    public void AddInfrastructure_RegistersEventServiceOptions()
    {
        var sp = Build();
        Assert.NotNull(sp.GetRequiredService<EventServiceOptions>());
    }

    [Fact]
    public void AddInfrastructure_RegistersIEventMapping()
    {
        var sp = Build();
        Assert.NotNull(sp.GetRequiredService<IEventMapping>());
    }

    [Fact]
    public void AddInfrastructure_ConfiguresEventServiceOptions()
    {
        var sp = Build(EventServiceMode.WORKER);
        var options = sp.GetRequiredService<EventServiceOptions>();
        Assert.Equal(EventServiceMode.WORKER, options.ServiceMode);
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    private sealed class StubOptionsConsumer : IServiceRegistrationOptions
    {
        private readonly Dictionary<Type, object> _builders = [];
        public ILogger DiagnosticLogger => NullLogger.Instance;
        public void Add<TOptions>(Action<TOptions> builder) where TOptions : class
            => _builders[typeof(TOptions)] = builder;
        public Action<TOptions>? GetOptionsBuilder<TOptions>() where TOptions : class
            => _builders.TryGetValue(typeof(TOptions), out var b) ? (Action<TOptions>)b : null;
    }

    private sealed class NullOutboxRepositoryFactory : IEventOutboxRepositoryFactory
    {
        public IEventOutboxRepository Create() => throw new NotImplementedException();
    }

    private sealed class NullOutboxRepository : IEventOutboxRepository
    {
        public void AddEvent<T>(T evt) where T : EventOutbox { }
        public void AddEvents<T>(IEnumerable<T> events) where T : EventOutbox { }
        public Task SaveFailuresAsync(IEnumerable<EventOutboxFailure> failures, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task HandledPublishedAsync(IEnumerable<long> outboxIds, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task RemoveAsync(IEnumerable<long> outboxIds, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task MarkAsSuccessAsync(IEnumerable<long> outboxIds, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task MarkAsFailuresAsync(IEnumerable<long> outboxIds, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task MarkAsPartialFailuresAsync(IEnumerable<long> outboxIds, CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class NullExecutionMetadataProvider : IExecutionMetadataProvider
    {
        private readonly NullExecutionMetadata _metadata = new();
        public IExecutionMetadata Initialize(ExecutionMetadataInitializationRequest request) => _metadata;
        public IExecutionMetadata GetCurrent() => _metadata;
        public void ThrowIfNotInitialized() { }

        private sealed class NullExecutionMetadata : IExecutionMetadata
        {
            public string RequestId => string.Empty;
            public string CorrelationId => string.Empty;
            public string CausationId => string.Empty;
            public string Protocol => string.Empty;
            public string RequestType => string.Empty;
            public StringValues this[string key] => default;
            public IEnumerable<string> Keys => [];
            public IEnumerable<StringValues> Values => [];
            public int Count => 0;
            public bool ContainsKey(string key) => false;
            public bool TryGetValue(string key, out StringValues value) { value = default; return false; }
            public IEnumerator<KeyValuePair<string, StringValues>> GetEnumerator() => Enumerable.Empty<KeyValuePair<string, StringValues>>().GetEnumerator();
            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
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

    private sealed class NullBlobStorage : IAzureBlobStorage
    {
        public Task EnsureContainerExistsAsync(string containerKey, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task UploadAsync(string containerKey, string blobName, Stream content, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<Stream> DownloadAsync(string containerKey, string blobName, CancellationToken cancellationToken) => Task.FromResult<Stream>(new MemoryStream());
        public Task DeleteAsync(string containerKey, string blobName, CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class NullSenderFactory : IAzureServiceBusSenderFactory
    {
        public IAzureServiceBusSender CreateSender(string queueOrTopicName) => throw new NotImplementedException();
    }

    private sealed class NullComponentsEntityTracker : ComponentsEntityTracker
    {
        public bool TrackEntityCalled { get; private set; }

        public void TrackEntity(object entity) => TrackEntityCalled = true;
        public IEnumerable<object> GetCreatedEntities() => [];
        public IEnumerable<object> GetModifiedEntities() => [];
        public IEnumerable<object> GetDeletedEntities() => [];
        public IEnumerable<T> GetTrackedEntities<T>() where T : class => [];
    }

    private sealed class NullComponentsGateway : ComponentsGateway
    {
        public Task<Guid> OpenTransactionAsync(CancellationToken cancellationToken = default) => Task.FromResult(Guid.NewGuid());
        public Task CommitTransactionAsync(Guid transactionKey, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task RollbackTransactionAsync(Guid transactionKey, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }
}
