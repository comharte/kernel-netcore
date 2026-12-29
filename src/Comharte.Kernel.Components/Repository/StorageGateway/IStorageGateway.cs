namespace Comharte.Kernel.Components.Repository.StorageGateway;

public interface IStorageGateway
{
    public Task<Guid> OpenTransactionAsync(CancellationToken cancellationToken = default);

    public Task CommitTransactionAsync(Guid transactionKey, CancellationToken cancellationToken = default);

    public Task RollbackTransactionAsync(Guid transactionKey, CancellationToken cancellationToken = default);
}
