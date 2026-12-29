namespace Comharte.Kernel.Components.Tests.Unit.Agents.Repository;

public class StorageGatewayTests
{
    [Fact]
    public async Task OpenTransactionAsync_ReturnsNonEmptyGuid()
    {
        var (context, accessor) = TestContextFactory.CreateWithAccessor();
        var gateway = new StorageGateway(accessor);

        var key = await gateway.OpenTransactionAsync(CancellationToken.None);

        Assert.NotEqual(Guid.Empty, key);
    }

    [Fact]
    public async Task CommitTransactionAsync_Throws_WhenTransactionNotOpened()
    {
        var (context, accessor) = TestContextFactory.CreateWithAccessor();
        var gateway = new StorageGateway(accessor);

        await Assert.ThrowsAsync<InternalServiceCriticalException>(
            () => gateway.CommitTransactionAsync(Guid.NewGuid(), CancellationToken.None));
    }

    [Fact]
    public async Task RollbackTransactionAsync_Throws_WhenTransactionNotOpened()
    {
        var (context, accessor) = TestContextFactory.CreateWithAccessor();
        var gateway = new StorageGateway(accessor);

        await Assert.ThrowsAsync<InternalServiceCriticalException>(
            () => gateway.RollbackTransactionAsync(Guid.NewGuid(), CancellationToken.None));
    }

    [Fact]
    public async Task CommitTransactionAsync_Throws_WhenWrongKeyProvided()
    {
        var (context, accessor) = TestContextFactory.CreateWithAccessor();
        var gateway = new StorageGateway(accessor);

        await gateway.OpenTransactionAsync(CancellationToken.None);

        await Assert.ThrowsAsync<InternalServiceCriticalException>(
            () => gateway.CommitTransactionAsync(Guid.NewGuid(), CancellationToken.None));
    }

    [Fact]
    public async Task OpenTransactionAsync_Throws_WhenCalledTwice()
    {
        var (context, accessor) = TestContextFactory.CreateWithAccessor();
        var gateway = new StorageGateway(accessor);

        await gateway.OpenTransactionAsync(CancellationToken.None);

        await Assert.ThrowsAsync<InternalServiceCriticalException>(
            () => gateway.OpenTransactionAsync(CancellationToken.None));
    }
}
