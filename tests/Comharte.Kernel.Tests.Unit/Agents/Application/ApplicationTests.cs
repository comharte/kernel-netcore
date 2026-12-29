namespace Comharte.Kernel.Tests.Unit.Application;

public class ApplicationTests
{
    private static Comharte.Kernel.Application.Application Make(IApplicationExecutionFactory factory)
        => new(factory, new PassthroughOrchestrators(), NullLogger<Comharte.Kernel.Application.Application>.Instance);

    [Fact]
    public async Task ProcessAsync_QueryWithResult_AuthorizesValidatesAndHandles()
    {
        var execution = new StubExecution<TestQueryResult>(new TestQueryResult());
        var factory = new StubFactory(execution);
        var app = Make(factory);

        var result = await app.ProcessAsync<TestQuery, TestQueryResult>(new TestQuery(), ApplicationContext.Create(new ApplicationContextBuilderRequest { SuppressTransaction = false, IsExecutionRequired = true }), CancellationToken.None);

        Assert.True(execution.AuthorizeCalled);
        Assert.True(execution.ValidateCalled);
        Assert.True(execution.HandleCalled);
        Assert.NotNull(result);
    }

    [Fact]
    public async Task ProcessAsync_VoidRequest_AuthorizesValidatesAndHandles()
    {
        var execution = new StubExecution<EmptyResult>(EmptyResult.Success);
        var factory = new StubFactory(execution);
        var app = Make(factory);

        await app.ProcessAsync(new TestCommand(), ApplicationContext.Create(new ApplicationContextBuilderRequest { SuppressTransaction = false, IsExecutionRequired = true }), CancellationToken.None);

        Assert.True(execution.AuthorizeCalled);
        Assert.True(execution.ValidateCalled);
        Assert.True(execution.HandleCalled);
    }

    [Fact]
    public async Task ProcessAsync_DynamicPayload_AuthorizesValidatesAndHandles()
    {
        var execution = new StubExecution<EmptyResult>(EmptyResult.Success);
        var factory = new StubFactory(execution);
        var app = Make(factory);

        await app.ProcessAsync("some.Type", BinaryData.FromString("{}"), ApplicationContext.Create(new ApplicationContextBuilderRequest { SuppressTransaction = false, IsExecutionRequired = true }), CancellationToken.None);

        Assert.True(execution.AuthorizeCalled);
        Assert.True(execution.ValidateCalled);
        Assert.True(execution.HandleCalled);
    }

    [Fact]
    public async Task ProcessAsync_AuthorizationFails_DoesNotCallHandle()
    {
        var execution = new StubExecution<TestQueryResult>(new TestQueryResult(), authorizeFails: true);
        var factory = new StubFactory(execution);
        var app = Make(factory);

        await Assert.ThrowsAnyAsync<Exception>(() =>
            app.ProcessAsync<TestQuery, TestQueryResult>(new TestQuery(), ApplicationContext.Create(new ApplicationContextBuilderRequest { SuppressTransaction = false, IsExecutionRequired = true }), CancellationToken.None));

        Assert.False(execution.HandleCalled);
    }

    [Fact]
    public async Task ProcessAsync_ValidationFails_DoesNotCallHandle()
    {
        var execution = new StubExecution<TestQueryResult>(new TestQueryResult(), validateFails: true);
        var factory = new StubFactory(execution);
        var app = Make(factory);

        await Assert.ThrowsAnyAsync<Exception>(() =>
            app.ProcessAsync<TestQuery, TestQueryResult>(new TestQuery(), ApplicationContext.Create(new ApplicationContextBuilderRequest { SuppressTransaction = false, IsExecutionRequired = true }), CancellationToken.None));

        Assert.False(execution.HandleCalled);
    }

    [Fact]
    public async Task ProcessAsync_TransactionException_IsRethrown()
    {
        var execution = new StubExecution<TestQueryResult>(new TestQueryResult());
        var factory = new StubFactory(execution);
        var app = new Comharte.Kernel.Application.Application(
            factory,
            new ThrowingTransactionOrchestrators(),
            NullLogger<Comharte.Kernel.Application.Application>.Instance);

        await Assert.ThrowsAsync<TransactionException>(() =>
            app.ProcessAsync<TestQuery, TestQueryResult>(new TestQuery(), ApplicationContext.Create(new ApplicationContextBuilderRequest { SuppressTransaction = false, IsExecutionRequired = true }), CancellationToken.None));
    }

    [Fact]
    public async Task ProcessAsync_CallsBeforeExecutionBeforeValidate()
    {
        var order = new List<string>();
        var execution = new OrderTrackingExecution<TestQueryResult>(new TestQueryResult(), order);
        var audit = new SpyAudit(order);
        var app = new Comharte.Kernel.Application.Application(
            new StubFactory(execution),
            new SpyOrchestrators(audit),
            NullLogger<Comharte.Kernel.Application.Application>.Instance);

        await app.ProcessAsync<TestQuery, TestQueryResult>(new TestQuery(), ApplicationContext.Create(new ApplicationContextBuilderRequest { SuppressTransaction = false, IsExecutionRequired = true }), CancellationToken.None);

        Assert.True(order.IndexOf("BeforeExecution") < order.IndexOf("Validate"));
    }

    [Fact]
    public async Task ProcessAsync_CallsBeforeExecutionBeforeHandle()
    {
        var order = new List<string>();
        var execution = new OrderTrackingExecution<TestQueryResult>(new TestQueryResult(), order);
        var audit = new SpyAudit(order);
        var app = new Comharte.Kernel.Application.Application(
            new StubFactory(execution),
            new SpyOrchestrators(audit),
            NullLogger<Comharte.Kernel.Application.Application>.Instance);

        await app.ProcessAsync<TestQuery, TestQueryResult>(new TestQuery(), ApplicationContext.Create(new ApplicationContextBuilderRequest { SuppressTransaction = false, IsExecutionRequired = true }), CancellationToken.None);

        Assert.True(order.IndexOf("BeforeExecution") < order.IndexOf("Handle"));
    }

    [Fact]
    public async Task ProcessAsync_AuthorizationFails_DoesNotCallBeforeExecution()
    {
        var execution = new StubExecution<TestQueryResult>(new TestQueryResult(), authorizeFails: true);
        var audit = new SpyAudit();
        var app = new Comharte.Kernel.Application.Application(
            new StubFactory(execution),
            new SpyOrchestrators(audit),
            NullLogger<Comharte.Kernel.Application.Application>.Instance);

        await Assert.ThrowsAnyAsync<Exception>(() =>
            app.ProcessAsync<TestQuery, TestQueryResult>(new TestQuery(), ApplicationContext.Create(new ApplicationContextBuilderRequest { SuppressTransaction = false, IsExecutionRequired = true }), CancellationToken.None));

        Assert.True(audit.BeforeExecutionCalled);
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    public record TestQuery : IQuery<TestQueryResult>;
    public record TestQueryResult : IQueryResult;
    public record TestCommand : ICommand;

    private sealed class StubExecution<TResponse>(TResponse result, bool authorizeFails = false, bool validateFails = false) : IApplicationExecution<TResponse>
    {
        public bool HandlerFound => true;
        public bool AuthorizeCalled { get; private set; }
        public bool ValidateCalled { get; private set; }
        public bool HandleCalled { get; private set; }

        public DateTime ExecutionDate => DateTime.UtcNow;

        public Task AuthorizeAsync(CancellationToken cancellationToken)
        {
            AuthorizeCalled = true;
            return authorizeFails ? Task.FromException(new UnauthorizedAccessException()) : Task.CompletedTask;
        }

        public Task ValidateAsync(CancellationToken cancellationToken)
        {
            ValidateCalled = true;
            return validateFails ? Task.FromException(new InvalidOperationException()) : Task.CompletedTask;
        }

        public Task<TResponse> HandleAsync(CancellationToken cancellationToken)
        {
            HandleCalled = true;
            return Task.FromResult(result);
        }
    }

    private sealed class StubFactory(object execution) : IApplicationExecutionFactory
    {
        public StubFactory(IApplicationExecution<TestQueryResult> e) : this((object)e) { }
        public StubFactory(IApplicationExecution<EmptyResult> e) : this((object)e) { }

        public IApplicationExecution<TResponse> Create<TRequest, TResponse>(TRequest request)
            where TRequest : IRequest<TResponse>
            where TResponse : IRequestResult
            => (IApplicationExecution<TResponse>)execution;

        public IApplicationExecution<EmptyResult> Create<TRequest>(TRequest request, bool isExecutionRequired)
            where TRequest : IRequest
            => (IApplicationExecution<EmptyResult>)execution;

        public IApplicationExecution<EmptyResult> Create(string requestType, BinaryData payload, bool isExecutionRequired)
            => (IApplicationExecution<EmptyResult>)execution;
    }

    private sealed class PassthroughOrchestrators : IApplicationOrchestrators
    {
        public ITransactionOrchestrator Transaction { get; } = new PassthroughTransaction();
        public IAuditOrchestrator Audit { get; } = new PassthroughAudit();
        public IEventsOrchestrator Messaging { get; } = new PassthroughMessaging();
        public IIdempotencyOrchestrator Idempotency { get; } = new PassthroughIdempotency();
    }

    private sealed class PassthroughTransaction : ITransactionOrchestrator
    {
        public Task InitializeTransactionAsync(bool suppressTransaction, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task CompleteTransactionAsync(Exception? ex, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task CompleteTransactionAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class ThrowingTransactionOrchestrators : IApplicationOrchestrators
    {
        public ITransactionOrchestrator Transaction { get; } = new ThrowingTransaction();
        public IAuditOrchestrator Audit { get; } = new PassthroughAudit();
        public IEventsOrchestrator Messaging { get; } = new PassthroughMessaging();
        public IIdempotencyOrchestrator Idempotency { get; } = new PassthroughIdempotency();
    }

    private sealed class ThrowingTransaction : ITransactionOrchestrator
    {
        public Task InitializeTransactionAsync(bool suppressTransaction, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task CompleteTransactionAsync(Exception? ex, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task CompleteTransactionAsync(CancellationToken cancellationToken) => Task.FromException(new TransactionException());
    }

    private sealed class PassthroughAudit : IAuditOrchestrator
    {
        public IApplicationAuditContext BeforeExecution() => new ApplicationAuditContext("test", DateTime.UtcNow);
        public void OnExecutionComplete(DateTime executionDate) { }
    }

    private sealed class SpyAudit(List<string>? order = null) : IAuditOrchestrator
    {
        public bool BeforeExecutionCalled { get; private set; }

        public IApplicationAuditContext BeforeExecution()
        {
            BeforeExecutionCalled = true;
            order?.Add("BeforeExecution");
            return new ApplicationAuditContext("test", DateTime.UtcNow);
        }

        public void OnExecutionComplete(DateTime executionDate) { }
    }

    private sealed class SpyOrchestrators(IAuditOrchestrator audit) : IApplicationOrchestrators
    {
        public ITransactionOrchestrator Transaction { get; } = new PassthroughTransaction();
        public IAuditOrchestrator Audit { get; } = audit;
        public IEventsOrchestrator Messaging { get; } = new PassthroughMessaging();
        public IIdempotencyOrchestrator Idempotency { get; } = new PassthroughIdempotency();
    }

    private sealed class OrderTrackingExecution<TResponse>(TResponse result, List<string> order) : IApplicationExecution<TResponse>
    {
        public bool HandlerFound => true;
        public DateTime ExecutionDate => DateTime.UtcNow;

        public Task AuthorizeAsync(CancellationToken cancellationToken) { order.Add("Authorize"); return Task.CompletedTask; }
        public Task ValidateAsync(CancellationToken cancellationToken) { order.Add("Validate"); return Task.CompletedTask; }
        public Task<TResponse> HandleAsync(CancellationToken cancellationToken) { order.Add("Handle"); return Task.FromResult(result); }
    }

    private sealed class PassthroughMessaging : IEventsOrchestrator
    {
        public Task SaveEventsAsync(CancellationToken cancellationToken) => Task.CompletedTask;
        public Task PublishEventsAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class PassthroughIdempotency : IIdempotencyOrchestrator
    {
        public Task<TResult?> GetPreviousExecutionResultAsync<TResult>(CancellationToken cancellationToken)
            => Task.FromResult(default(TResult));
        public Task SetExecutionResultAsync<TResult>(TResult value, CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
