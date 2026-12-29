namespace Comharte.Kernel.Application.Orchestrators;

internal interface ITransactionOrchestrator
{
    public Task InitializeTransactionAsync(bool suppressTransaction, CancellationToken cancellationToken);

    public Task CompleteTransactionAsync(Exception? ex, CancellationToken cancellationToken);

    public Task CompleteTransactionAsync(CancellationToken cancellationToken);
}

internal sealed class TransactionOrchestrator : ITransactionOrchestrator
{
    private enum TransactionState
    {
        Uninitialized,
        Active,
        RolledBack,
        Committed
    }

    private readonly IStorageGateway _storageGateway;

    private bool _suppressTransaction;

    private Guid _transactionKey;

    private TransactionState _transactionState = TransactionState.Uninitialized;

    public TransactionOrchestrator(IStorageGateway storageGateway)
    {
        _transactionKey = Guid.Empty;
        _storageGateway = storageGateway;
    }

    private bool CheckTransactionState(TransactionState expected)
        => _transactionState == expected;

    private void ThrowIfInvalidTransactionState(TransactionState expectedState)
        => _ = !CheckTransactionState(expectedState)
            ? throw new InternalServiceException($"Invalid transaction state. Expected: {expectedState}, Actual: {_transactionState}.")
            : true;

    private void ChangeTransactionState(TransactionState newState)
        => _transactionState = newState;

    private static bool CommitOnException(Exception? ex)
        => ex == null || ex.IsTransactional();

    private async Task BeginTransactionAsync(CancellationToken cancellationToken)
    {
        ThrowIfInvalidTransactionState(TransactionState.Uninitialized);

        _transactionKey = await _storageGateway.OpenTransactionAsync(cancellationToken);

        ChangeTransactionState(TransactionState.Active);
    }

    private async Task CommitTransactionAsync(CancellationToken cancellationToken)
    {
        ThrowIfInvalidTransactionState(TransactionState.Active);

        var commited = await _storageGateway.TryCommitTransactionAsync(_transactionKey, true, cancellationToken);

        ChangeTransactionState(commited ? TransactionState.Committed : TransactionState.RolledBack);

        if (!commited)
        {
            throw new TransactionException();
        }
    }

    private async Task RollbackTransactionAsync(CancellationToken cancellationToken)
    {
        ThrowIfInvalidTransactionState(TransactionState.Active);

        await _storageGateway.RollbackTransactionAsync(_transactionKey, cancellationToken);

        ChangeTransactionState(TransactionState.RolledBack);
    }

    public async Task CompleteTransactionAsync(Exception? ex, CancellationToken cancellationToken)
    {
        if (_suppressTransaction)
        {
            return;
        }
        else if (CommitOnException(ex))
        {
            await CommitTransactionAsync(cancellationToken);
        }
        else if (CheckTransactionState(TransactionState.Active))
        {
            await RollbackTransactionAsync(cancellationToken);
        }
    }

    public async Task CompleteTransactionAsync(CancellationToken cancellationToken)
        => await CompleteTransactionAsync(null, cancellationToken);

    public async Task InitializeTransactionAsync(bool suppressTransaction, CancellationToken cancellationToken)
    {
        _suppressTransaction = suppressTransaction;

        if (suppressTransaction)
        {
            return;
        }

        await BeginTransactionAsync(cancellationToken);
    }
}