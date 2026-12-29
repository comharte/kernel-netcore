namespace Comharte.Kernel.Components.Repository.StorageGateway;

internal class StorageGateway : IStorageGateway
{
    private enum TransactionState
    {
        Uninitialized,
        Initialized,
        Completed
    }

    private readonly IDomainDatabaseContextAccessor _databaseAccessor;

    private readonly object _transactionLock = new();

    private readonly Guid _transactionKey;

    private TransactionState _transactionState;

    public StorageGateway(IDomainDatabaseContextAccessor databaseAccessor)
    {
        _transactionKey = Guid.NewGuid();
        _transactionState = TransactionState.Uninitialized;
        _databaseAccessor = databaseAccessor;
    }

    private void ChangeTransactionState(Guid transactionKey, TransactionState fromState, TransactionState toState)
    {
        lock (_transactionLock)
        {
            if (!_transactionKey.Equals(transactionKey))
            {
                throw new InternalServiceCriticalException("Invalid transaction key.");
            }
            if (!_transactionState.Equals(fromState))
            {
                throw new InternalServiceCriticalException($"Transaction is not in the expected state: {fromState}.");
            }
            _transactionState = toState;
        }
    }

    public async Task<Guid> OpenTransactionAsync(CancellationToken cancellationToken = default)
    {
        ChangeTransactionState(_transactionKey, TransactionState.Uninitialized, TransactionState.Initialized);
        await _databaseAccessor.Context.Database.BeginTransactionAsync(cancellationToken);
        return _transactionKey;
    }

    public async Task CommitTransactionAsync(Guid transactionKey, CancellationToken cancellationToken = default)
    {
        ChangeTransactionState(transactionKey, TransactionState.Initialized, TransactionState.Completed);
        await _databaseAccessor.Context.SaveChangesAsync(cancellationToken);
        await _databaseAccessor.Context.Database.CommitTransactionAsync(cancellationToken);
    }

    public async Task RollbackTransactionAsync(Guid transactionKey, CancellationToken cancellationToken = default)
    {
        ChangeTransactionState(transactionKey, TransactionState.Initialized, TransactionState.Completed);
        await _databaseAccessor.Context.Database.RollbackTransactionAsync(cancellationToken);
    }
}