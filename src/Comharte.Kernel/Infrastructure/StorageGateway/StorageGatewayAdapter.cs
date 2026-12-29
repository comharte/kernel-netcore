using KernelGateway = Comharte.Kernel.Application.Services.IStorageGateway;
using ComponentsGateway = Comharte.Kernel.Components.Repository.StorageGateway.IStorageGateway;

namespace Comharte.Kernel.Infrastructure.StorageGateway;

internal sealed class StorageGatewayAdapter : KernelGateway
{
    private readonly ComponentsGateway _inner;
    private readonly ILogger<StorageGatewayAdapter> _logger;

    public StorageGatewayAdapter(ComponentsGateway inner, ILogger<StorageGatewayAdapter> logger)
    {
        _inner = inner;
        _logger = logger;
    }

    public Task<Guid> OpenTransactionAsync(CancellationToken cancellationToken)
        => _inner.OpenTransactionAsync(cancellationToken);

    public async Task<bool> TryCommitTransactionAsync(Guid transactionKey, bool withRollbackOnFailure, CancellationToken cancellationToken)
    {
        try
        {
            await _inner.CommitTransactionAsync(transactionKey, cancellationToken);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Transaction {TransactionKey} could not be committed.", transactionKey);
            return false;
        }
    }

    public Task RollbackTransactionAsync(Guid transactionKey, CancellationToken cancellationToken)
        => _inner.RollbackTransactionAsync(transactionKey, cancellationToken);
}
