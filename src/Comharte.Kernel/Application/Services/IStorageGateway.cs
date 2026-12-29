namespace Comharte.Kernel.Application.Services;

public interface IStorageGateway
{
    Task<Guid> OpenTransactionAsync(CancellationToken cancellationToken);

    Task<bool> TryCommitTransactionAsync(Guid transactionKey, bool withRollbackOnFailure, CancellationToken cancellationToken);

    Task RollbackTransactionAsync(Guid transactionKey, CancellationToken cancellationToken);
}
