using Comharte.Kernel.Infrastructure.StorageGateway;
using ComponentsGateway = Comharte.Kernel.Components.Repository.StorageGateway.IStorageGateway;

namespace Comharte.Kernel.Tests.Unit.Infrastructure;

public class StorageGatewayAdapterTests
{
    private static readonly Guid _transactionKey = Guid.NewGuid();

    // ── OpenTransactionAsync ──────────────────────────────────────────────

    [Fact]
    public async Task OpenTransactionAsync_DelegatesToInner()
    {
        var inner = new StubComponentsGateway(transactionKey: _transactionKey);
        var adapter = new StorageGatewayAdapter(inner, NullLogger<StorageGatewayAdapter>.Instance);

        var key = await adapter.OpenTransactionAsync(CancellationToken.None);

        Assert.True(inner.OpenCalled);
        Assert.Equal(_transactionKey, key);
    }

    // ── TryCommitTransactionAsync ─────────────────────────────────────────

    [Fact]
    public async Task TryCommitTransactionAsync_CommitSucceeds_ReturnsTrue()
    {
        var inner = new StubComponentsGateway();
        var adapter = new StorageGatewayAdapter(inner, NullLogger<StorageGatewayAdapter>.Instance);

        var result = await adapter.TryCommitTransactionAsync(_transactionKey, true, CancellationToken.None);

        Assert.True(result);
        Assert.True(inner.CommitCalled);
    }

    [Fact]
    public async Task TryCommitTransactionAsync_CommitThrows_ReturnsFalse()
    {
        var inner = new StubComponentsGateway(commitThrows: true);
        var adapter = new StorageGatewayAdapter(inner, NullLogger<StorageGatewayAdapter>.Instance);

        var result = await adapter.TryCommitTransactionAsync(_transactionKey, true, CancellationToken.None);

        Assert.False(result);
    }

    [Fact]
    public async Task TryCommitTransactionAsync_PassesTransactionKey()
    {
        var inner = new StubComponentsGateway();
        var adapter = new StorageGatewayAdapter(inner, NullLogger<StorageGatewayAdapter>.Instance);

        await adapter.TryCommitTransactionAsync(_transactionKey, true, CancellationToken.None);

        Assert.Equal(_transactionKey, inner.CommittedKey);
    }

    // ── RollbackTransactionAsync ──────────────────────────────────────────

    [Fact]
    public async Task RollbackTransactionAsync_DelegatesToInner()
    {
        var inner = new StubComponentsGateway();
        var adapter = new StorageGatewayAdapter(inner, NullLogger<StorageGatewayAdapter>.Instance);

        await adapter.RollbackTransactionAsync(_transactionKey, CancellationToken.None);

        Assert.True(inner.RollbackCalled);
        Assert.Equal(_transactionKey, inner.RolledBackKey);
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    private sealed class StubComponentsGateway(bool commitThrows = false, Guid? transactionKey = null) : ComponentsGateway
    {
        private readonly Guid _key = transactionKey ?? Guid.NewGuid();

        public bool OpenCalled { get; private set; }
        public bool CommitCalled { get; private set; }
        public bool RollbackCalled { get; private set; }
        public Guid CommittedKey { get; private set; }
        public Guid RolledBackKey { get; private set; }

        public Task<Guid> OpenTransactionAsync(CancellationToken cancellationToken = default)
        {
            OpenCalled = true;
            return Task.FromResult(_key);
        }

        public Task CommitTransactionAsync(Guid transactionKey, CancellationToken cancellationToken = default)
        {
            CommitCalled = true;
            CommittedKey = transactionKey;
            if (commitThrows) throw new InvalidOperationException("commit failed");
            return Task.CompletedTask;
        }

        public Task RollbackTransactionAsync(Guid transactionKey, CancellationToken cancellationToken = default)
        {
            RollbackCalled = true;
            RolledBackKey = transactionKey;
            return Task.CompletedTask;
        }
    }
}
