using Comharte.Kernel.Application.Worker;

namespace Comharte.Kernel.Tests.Unit.Application;

public class ApplicationWorkerTests
{
    // ── ProcessAsync with buildContext func ───────────────────────────────

    [Fact]
    public async Task ProcessAsync_TypedRequest_CallsApplicationProcessAsync()
    {
        var stubApplication = new StubApplication();
        var scopeFactory = MakeScopeFactory(stubApplication: stubApplication);
        var worker = new ApplicationWorker(scopeFactory);

        await worker.ProcessAsync<TestRequest, TestResponse>(
            new TestRequest(),
            _ => ApplicationContext.Create(new ApplicationContextBuilderRequest { SuppressTransaction = false, IsExecutionRequired = true }),
            CancellationToken.None);

        Assert.True(stubApplication.ProcessAsyncCalled);
    }

    [Fact]
    public async Task ProcessAsync_WithBuildContextFunc_InvokesBuildContextDelegate()
    {
        var scopeFactory = MakeScopeFactory();
        var worker = new ApplicationWorker(scopeFactory);
        var called = false;

        await worker.ProcessAsync<TestCommand>(
            new TestCommand(),
            _ => { called = true; return ApplicationContext.Create(new ApplicationContextBuilderRequest { SuppressTransaction = false, IsExecutionRequired = true }); },
            CancellationToken.None);

        Assert.True(called);
    }

    // ── ProcessAsync with ApplicationWorkerContext ────────────────────────

    [Fact]
    public async Task ProcessAsync_WithWorkerContext_UseSystemIdentity_True_CallsAuthenticateSystem()
    {
        var contextBuilder = new SpyApplicationContextBuilder();
        var scopeFactory = MakeScopeFactory(contextBuilder: contextBuilder);
        var worker = new ApplicationWorker(scopeFactory);

        await worker.ProcessAsync<TestCommand>(
            new TestCommand(),
            new ApplicationWorkerContext
            {
                Protocol = "test",
                UseSystemIdentity = true,
            },
            CancellationToken.None);

        Assert.True(contextBuilder.AuthenticateSystemCalled);
        Assert.False(contextBuilder.AuthenticateAnonymousCalled);
    }

    [Fact]
    public async Task ProcessAsync_WithWorkerContext_UseSystemIdentity_False_CallsAuthenticateAnonymous()
    {
        var contextBuilder = new SpyApplicationContextBuilder();
        var scopeFactory = MakeScopeFactory(contextBuilder: contextBuilder);
        var worker = new ApplicationWorker(scopeFactory);

        await worker.ProcessAsync<TestCommand>(
            new TestCommand(),
            new ApplicationWorkerContext
            {
                Protocol = "test",
                UseSystemIdentity = false,
            },
            CancellationToken.None);

        Assert.False(contextBuilder.AuthenticateSystemCalled);
        Assert.True(contextBuilder.AuthenticateAnonymousCalled);
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    public record TestRequest : IRequest<TestResponse>;
    public record TestResponse : IRequestResult;
    public record TestCommand : IRequest;

    private static IServiceScopeFactory MakeScopeFactory(
        SpyApplicationContextBuilder? contextBuilder = null,
        StubApplication? stubApplication = null)
        => new StubServiceScopeFactory(
            contextBuilder ?? new SpyApplicationContextBuilder(),
            stubApplication ?? new StubApplication());

    private sealed class StubApplication : IApplication
    {
        public bool ProcessAsyncCalled { get; private set; }

        public Task<TResponse> ProcessAsync<TRequest, TResponse>(TRequest request, ApplicationContext context, CancellationToken cancellationToken)
            where TRequest : IRequest<TResponse>
            where TResponse : IRequestResult
        {
            ProcessAsyncCalled = true;
            return Task.FromResult(default(TResponse)!);
        }

        public Task<EmptyResult> ProcessAsync<TRequest>(TRequest request, ApplicationContext context, CancellationToken cancellationToken)
            where TRequest : IRequest
        {
            ProcessAsyncCalled = true;
            return Task.FromResult(EmptyResult.Success);
        }

        public Task<EmptyResult> ProcessAsync(string requestType, BinaryData payload, ApplicationContext context, CancellationToken cancellationToken)
        {
            ProcessAsyncCalled = true;
            return Task.FromResult(EmptyResult.Success);
        }
    }

    /// <summary>
    /// Spy that tracks which identity configure calls were made.
    /// </summary>
    internal sealed class SpyApplicationContextBuilder : IApplicationContextBuilder
    {
        public bool AuthenticateSystemCalled { get; internal set; }
        public bool AuthenticateAnonymousCalled { get; internal set; }

        public ApplicationContext Build(
            ApplicationContextBuilderRequest builderRequest,
            Action<IIdentityProvider> configureIdentity,
            Action<IExecutionMetadataProvider> configureMetadata)
        {
            var identityProvider = new SpyIdentityProvider(this);
            configureIdentity(identityProvider);
            configureMetadata(new StubMetadataProvider());
            return ApplicationContext.Create(builderRequest);
        }
    }

    private sealed class SpyIdentityProvider : IIdentityProvider
    {
        private readonly SpyApplicationContextBuilder _spy;

        public SpyIdentityProvider(SpyApplicationContextBuilder spy) => _spy = spy;

        public IIdentity GetIdentity() => Identity.SYSTEM;
        public void Authenticate(System.Security.Claims.ClaimsPrincipal claimsPrincipal) { }
        public bool TryAuthenticate(System.Security.Claims.ClaimsPrincipal claimsPrincipal) => true;
        public IIdentity AuthenticateSystem() { _spy.AuthenticateSystemCalled = true; return Identity.SYSTEM; }
        public IIdentity AuthenticateAnonymous() { _spy.AuthenticateAnonymousCalled = true; return Identity.ANONYMOUS; }
        public void ThrowIfNotConfigured() { }
    }

    private sealed class StubMetadataProvider : IExecutionMetadataProvider
    {
        public IExecutionMetadata Initialize(ExecutionMetadataInitializationRequest request) => new StubMetadata();
        public IExecutionMetadata GetCurrent() => new StubMetadata();
        public void ThrowIfNotInitialized() { }
    }

    private sealed class StubMetadata : IExecutionMetadata
    {
        public string RequestId => Guid.NewGuid().ToString();
        public string CorrelationId => Guid.NewGuid().ToString();
        public string CausationId => string.Empty;
        public string Protocol => "test";
        public string RequestType => "test";
        public StringValues this[string key] => default;
        public IEnumerable<string> Keys => [];
        public IEnumerable<StringValues> Values => [];
        public int Count => 0;
        public bool ContainsKey(string key) => false;
        public bool TryGetValue(string key, out StringValues value) { value = default; return false; }
        public IEnumerator<KeyValuePair<string, StringValues>> GetEnumerator()
            => Enumerable.Empty<KeyValuePair<string, StringValues>>().GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    private sealed class StubServiceScopeFactory : IServiceScopeFactory
    {
        private readonly SpyApplicationContextBuilder _contextBuilder;
        private readonly StubApplication _application;

        public StubServiceScopeFactory(SpyApplicationContextBuilder contextBuilder, StubApplication application)
        {
            _contextBuilder = contextBuilder;
            _application = application;
        }

        public IServiceScope CreateScope() => new StubServiceScope(_contextBuilder, _application);
    }

    private sealed class StubServiceScope : IServiceScope
    {
        public IServiceProvider ServiceProvider { get; }

        public StubServiceScope(SpyApplicationContextBuilder contextBuilder, StubApplication application)
            => ServiceProvider = new StubServiceProvider(contextBuilder, application);

        public void Dispose() { }
    }

    private sealed class StubServiceProvider : IServiceProvider
    {
        private readonly SpyApplicationContextBuilder _contextBuilder;
        private readonly StubApplication _application;

        public StubServiceProvider(SpyApplicationContextBuilder contextBuilder, StubApplication application)
        {
            _contextBuilder = contextBuilder;
            _application = application;
        }

        public object? GetService(Type serviceType)
        {
            if (serviceType == typeof(IApplicationContextBuilder)) return _contextBuilder;
            if (serviceType == typeof(IApplication)) return _application;
            return null;
        }
    }
}
