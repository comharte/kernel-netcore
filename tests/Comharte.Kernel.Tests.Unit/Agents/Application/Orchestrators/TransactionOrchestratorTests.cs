namespace Comharte.Kernel.Tests.Unit.Application.Orchestrators;

public class TransactionOrchestratorTests
{
    // ── InitializeTransactionAsync ────────────────────────────────────────

    [Fact]
    public async Task InitializeTransactionAsync_SuppressTransaction_DoesNotOpenTransaction()
    {
        var gateway = new StubStorageGateway();
        var orchestrator = new TransactionOrchestrator(gateway);

        await orchestrator.InitializeTransactionAsync(suppressTransaction: true, CancellationToken.None);

        Assert.False(gateway.OpenTransactionCalled);
    }

    [Fact]
    public async Task InitializeTransactionAsync_NotSuppressed_OpensTransaction()
    {
        var gateway = new StubStorageGateway();
        var orchestrator = new TransactionOrchestrator(gateway);

        await orchestrator.InitializeTransactionAsync(suppressTransaction: false, CancellationToken.None);

        Assert.True(gateway.OpenTransactionCalled);
    }

    // ── CompleteTransactionAsync — success path ───────────────────────────

    [Fact]
    public async Task CompleteTransactionAsync_NoException_CommitsTransaction()
    {
        var gateway = new StubStorageGateway();
        var orchestrator = new TransactionOrchestrator(gateway);
        await orchestrator.InitializeTransactionAsync(false, CancellationToken.None);

        await orchestrator.CompleteTransactionAsync(CancellationToken.None);

        Assert.True(gateway.CommitCalled);
    }

    [Fact]
    public async Task CompleteTransactionAsync_TransactionalException_CommitsTransaction()
    {
        var gateway = new StubStorageGateway();
        var orchestrator = new TransactionOrchestrator(gateway);
        await orchestrator.InitializeTransactionAsync(false, CancellationToken.None);

        var ex = new InvalidOperationException("transactional");
        ex.SetTransactional();
        await orchestrator.CompleteTransactionAsync(ex, CancellationToken.None);

        Assert.True(gateway.CommitCalled);
        Assert.False(gateway.RollbackCalled);
    }

    [Fact]
    public async Task CompleteTransactionAsync_NonTransactionalException_RollsBack()
    {
        var gateway = new StubStorageGateway();
        var orchestrator = new TransactionOrchestrator(gateway);
        await orchestrator.InitializeTransactionAsync(false, CancellationToken.None);

        await orchestrator.CompleteTransactionAsync(new InvalidOperationException("non-transactional"), CancellationToken.None);

        Assert.True(gateway.RollbackCalled);
        Assert.False(gateway.CommitCalled);
    }

    [Fact]
    public async Task CompleteTransactionAsync_CommitReturnsFalse_ThrowsTransactionException()
    {
        var gateway = new StubStorageGateway(commitResult: false);
        var orchestrator = new TransactionOrchestrator(gateway);
        await orchestrator.InitializeTransactionAsync(false, CancellationToken.None);

        await Assert.ThrowsAsync<TransactionException>(() => orchestrator.CompleteTransactionAsync(CancellationToken.None));
    }

    // ── CompleteTransactionAsync — suppressed ─────────────────────────────

    [Fact]
    public async Task CompleteTransactionAsync_Suppressed_DoesNotCallGateway()
    {
        var gateway = new StubStorageGateway();
        var orchestrator = new TransactionOrchestrator(gateway);
        await orchestrator.InitializeTransactionAsync(suppressTransaction: true, CancellationToken.None);

        await orchestrator.CompleteTransactionAsync(CancellationToken.None);

        Assert.False(gateway.CommitCalled);
        Assert.False(gateway.RollbackCalled);
    }

    // ── CompleteTransactionAsync — before initialization ──────────────────

    [Fact]
    public async Task CompleteTransactionAsync_BeforeInit_NonTransactionalException_DoesNotThrow()
    {
        var gateway = new StubStorageGateway();
        var orchestrator = new TransactionOrchestrator(gateway);

        var ex = await Record.ExceptionAsync(() =>
            orchestrator.CompleteTransactionAsync(new InvalidOperationException(), CancellationToken.None));

        Assert.Null(ex);
        Assert.False(gateway.RollbackCalled);
    }

    [Fact]
    public async Task CompleteTransactionAsync_BeforeInit_NoException_ThrowsInternalServiceException()
    {
        var gateway = new StubStorageGateway();
        var orchestrator = new TransactionOrchestrator(gateway);

        await Assert.ThrowsAsync<InternalServiceException>(() =>
            orchestrator.CompleteTransactionAsync(CancellationToken.None));
    }

    // ── Correct transactionKey passed to gateway ──────────────────────────

    [Fact]
    public async Task CompleteTransactionAsync_PassesTransactionKeyFromOpen()
    {
        var expectedKey = Guid.NewGuid();
        var gateway = new StubStorageGateway(transactionKey: expectedKey);
        var orchestrator = new TransactionOrchestrator(gateway);
        await orchestrator.InitializeTransactionAsync(false, CancellationToken.None);

        await orchestrator.CompleteTransactionAsync(CancellationToken.None);

        Assert.Equal(expectedKey, gateway.CommittedKey);
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    private sealed class StubStorageGateway(bool commitResult = true, Guid? transactionKey = null) : IStorageGateway
    {
        private readonly Guid _transactionKey = transactionKey ?? Guid.NewGuid();

        public bool OpenTransactionCalled { get; private set; }
        public bool CommitCalled { get; private set; }
        public bool RollbackCalled { get; private set; }
        public Guid CommittedKey { get; private set; }

        public Task<Guid> OpenTransactionAsync(CancellationToken cancellationToken)
        {
            OpenTransactionCalled = true;
            return Task.FromResult(_transactionKey);
        }

        public Task<bool> TryCommitTransactionAsync(Guid transactionKey, bool withRollbackOnFailure, CancellationToken cancellationToken)
        {
            CommitCalled = true;
            CommittedKey = transactionKey;
            return Task.FromResult(commitResult);
        }

        public Task RollbackTransactionAsync(Guid transactionKey, CancellationToken cancellationToken)
        {
            RollbackCalled = true;
            return Task.CompletedTask;
        }
    }
}
