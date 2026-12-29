using Azure.Messaging.ServiceBus;
using Comharte.Kernel.Hosting.Messaging.AzureServiceBus;

namespace Comharte.Kernel.Tests.Unit.Hosting.Messaging;

public class AzureServiceBusProcessorMessageHandlerTests
{
    private static ProcessMessageEventArgs MakeArgs(
        string subject = "Test.Subject",
        string messageId = "msg-id",
        string correlationId = "corr-id",
        IDictionary<string, object>? applicationProperties = null,
        CancellationToken cancellationToken = default)
    {
        var message = ServiceBusModelFactory.ServiceBusReceivedMessage(
            body: BinaryData.FromString("{}"),
            subject: subject,
            messageId: messageId,
            correlationId: correlationId,
            properties: applicationProperties ?? new Dictionary<string, object>());
        return new ProcessMessageEventArgs(message, receiver: null!, identifier: "test", cancellationToken);
    }

    // ── Dispatch ──────────────────────────────────────────────────────────

    [Fact]
    public async Task Handle_UsesMessageSubjectAsRequestType()
    {
        var spy = new SpyApplicationWorker();
        var handler = new AzureServiceBusProcessorMessageHandler(spy);

        await handler.Handle(MakeArgs(subject: "My.Request"), CancellationToken.None);

        Assert.Equal("My.Request", spy.CapturedRequestType);
    }

    [Fact]
    public async Task Handle_UsesMessageBodyAsPayload()
    {
        var spy = new SpyApplicationWorker();
        var handler = new AzureServiceBusProcessorMessageHandler(spy);
        var args = MakeArgs();

        await handler.Handle(args, CancellationToken.None);

        Assert.Equal(args.Message.Body.ToArray(), spy.CapturedPayload!.ToArray());
    }

    [Fact]
    public async Task Handle_ForwardsExecutionCancellation()
    {
        var spy = new SpyApplicationWorker();
        var handler = new AzureServiceBusProcessorMessageHandler(spy);
        using var cts = new CancellationTokenSource();

        await handler.Handle(MakeArgs(), cts.Token);

        Assert.Equal(cts.Token, spy.CapturedCancellationToken);
    }

    // ── WorkerContext ─────────────────────────────────────────────────────

    [Fact]
    public async Task Handle_WorkerContext_IsExecutionRequired_IsFalse()
    {
        var spy = new SpyApplicationWorker();
        var handler = new AzureServiceBusProcessorMessageHandler(spy);

        await handler.Handle(MakeArgs(), CancellationToken.None);

        var ctx = spy.InvokeContext(new SpyContextBuilder());
        Assert.False(ctx.CapturedRequest!.IsExecutionRequired);
    }

    [Fact]
    public async Task Handle_WorkerContext_SuppressTransaction_IsFalse()
    {
        var spy = new SpyApplicationWorker();
        var handler = new AzureServiceBusProcessorMessageHandler(spy);

        await handler.Handle(MakeArgs(), CancellationToken.None);

        var ctx = spy.InvokeContext(new SpyContextBuilder());
        Assert.False(ctx.CapturedRequest!.SuppressTransaction);
    }

    [Fact]
    public async Task Handle_WorkerContext_UseSystemIdentity_IsTrue()
    {
        var spy = new SpyApplicationWorker();
        var handler = new AzureServiceBusProcessorMessageHandler(spy);

        await handler.Handle(MakeArgs(), CancellationToken.None);

        var ctx = spy.InvokeContext(new SpyContextBuilder());
        Assert.True(ctx.AuthenticateSystemCalled);
    }

    [Fact]
    public async Task Handle_WorkerContext_Protocol_IsAmqpAsb()
    {
        var spy = new SpyApplicationWorker();
        var handler = new AzureServiceBusProcessorMessageHandler(spy);

        await handler.Handle(MakeArgs(), CancellationToken.None);

        var ctx = spy.InvokeContext(new SpyContextBuilder());
        Assert.Equal("amqp-asb", ctx.CapturedMetadataRequest!.Protocol);
    }

    [Fact]
    public async Task Handle_WorkerContext_CausationId_ReadFromApplicationProperties()
    {
        var spy = new SpyApplicationWorker();
        var handler = new AzureServiceBusProcessorMessageHandler(spy);
        var properties = new Dictionary<string, object> { ["CausationId"] = "caus-abc" };

        await handler.Handle(MakeArgs(applicationProperties: properties), CancellationToken.None);

        var ctx = spy.InvokeContext(new SpyContextBuilder());
        Assert.Equal("caus-abc", ctx.CapturedMetadataRequest!.CausationId);
    }

    [Fact]
    public async Task Handle_WorkerContext_CausationId_NullWhenNotInApplicationProperties()
    {
        var spy = new SpyApplicationWorker();
        var handler = new AzureServiceBusProcessorMessageHandler(spy);

        await handler.Handle(MakeArgs(applicationProperties: new Dictionary<string, object>()), CancellationToken.None);

        var ctx = spy.InvokeContext(new SpyContextBuilder());
        Assert.Null(ctx.CapturedMetadataRequest!.CausationId);
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    private sealed class SpyApplicationWorker : IApplicationWorker
    {
        public string? CapturedRequestType { get; private set; }
        public BinaryData? CapturedPayload { get; private set; }
        public CancellationToken CapturedCancellationToken { get; private set; }
        private Func<IApplicationContextBuilder, ApplicationContext>? _capturedBuildContext;

        public SpyContextBuilder InvokeContext(SpyContextBuilder builder)
        {
            _capturedBuildContext!(builder);
            return builder;
        }

        public Task<EmptyResult> ProcessAsync(string requestType, BinaryData payload, Func<IApplicationContextBuilder, ApplicationContext> buildContext, CancellationToken cancellationToken)
        {
            CapturedRequestType = requestType;
            CapturedPayload = payload;
            CapturedCancellationToken = cancellationToken;
            _capturedBuildContext = buildContext;
            return Task.FromResult(EmptyResult.Success);
        }

        public Task<TResponse> ProcessAsync<TRequest, TResponse>(TRequest request, Func<IApplicationContextBuilder, ApplicationContext> buildContext, CancellationToken cancellationToken)
            where TRequest : IRequest<TResponse>
            where TResponse : IRequestResult
            => Task.FromResult(default(TResponse)!);

        public Task<EmptyResult> ProcessAsync<TRequest>(TRequest request, Func<IApplicationContextBuilder, ApplicationContext> buildContext, CancellationToken cancellationToken)
            where TRequest : IRequest
            => Task.FromResult(EmptyResult.Success);
    }

    internal sealed class SpyContextBuilder : IApplicationContextBuilder
    {
        public ApplicationContextBuilderRequest? CapturedRequest { get; private set; }
        public bool AuthenticateSystemCalled { get; private set; }
        public ExecutionMetadataInitializationRequest? CapturedMetadataRequest { get; private set; }

        public ApplicationContext Build(
            ApplicationContextBuilderRequest builderRequest,
            Action<IIdentityProvider> configureIdentity,
            Action<IExecutionMetadataProvider> configureMetadata)
        {
            CapturedRequest = builderRequest;
            configureIdentity(new SpyIdentityProvider(this));
            configureMetadata(new SpyMetadataProvider(this));
            return ApplicationContext.Create(builderRequest);
        }

        private sealed class SpyIdentityProvider(SpyContextBuilder spy) : IIdentityProvider
        {
            public IIdentity GetIdentity() => Identity.SYSTEM;
            public void Authenticate(ClaimsPrincipal claimsPrincipal) { }
            public bool TryAuthenticate(ClaimsPrincipal claimsPrincipal) => true;
            public IIdentity AuthenticateSystem() { spy.AuthenticateSystemCalled = true; return Identity.SYSTEM; }
            public IIdentity AuthenticateAnonymous() => Identity.ANONYMOUS;
            public void ThrowIfNotConfigured() { }
        }

        private sealed class SpyMetadataProvider(SpyContextBuilder spy) : IExecutionMetadataProvider
        {
            public IExecutionMetadata Initialize(ExecutionMetadataInitializationRequest request)
            {
                spy.CapturedMetadataRequest = request;
                return new StubMetadata();
            }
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
    }
}
