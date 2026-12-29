using Comharte.Kernel.Components.Azure.BlobStorage;
using Comharte.Kernel.Infrastructure.Files;

namespace Comharte.Kernel.Tests.Unit.Infrastructure.Files;

public class FilesAdapterTests
{
    private static readonly FilePath _filePath = new() { Directory = "files", FileGlobalId = Guid.NewGuid() };

    // ── UploadAsync ───────────────────────────────────────────────────────

    [Fact]
    public async Task UploadAsync_DelegatesToBlobStorage()
    {
        var blob = new StubAzureBlobStorage();
        var adapter = new FilesAdapter(blob, NullLogger<FilesAdapter>.Instance);
        var content = new MemoryStream([1, 2, 3]);

        await adapter.UploadAsync(_filePath, content, CancellationToken.None);

        Assert.True(blob.UploadCalled);
    }

    [Fact]
    public async Task UploadAsync_PassesContainerKeyAsDirectory()
    {
        var blob = new StubAzureBlobStorage();
        var adapter = new FilesAdapter(blob, NullLogger<FilesAdapter>.Instance);

        await adapter.UploadAsync(_filePath, new MemoryStream(), CancellationToken.None);

        Assert.Equal(_filePath.Directory, blob.LastContainerKey);
    }

    [Fact]
    public async Task UploadAsync_PassesBlobNameAsFileGlobalId()
    {
        var blob = new StubAzureBlobStorage();
        var adapter = new FilesAdapter(blob, NullLogger<FilesAdapter>.Instance);

        await adapter.UploadAsync(_filePath, new MemoryStream(), CancellationToken.None);

        Assert.Equal(_filePath.FileGlobalId.ToString(), blob.LastBlobName);
    }

    [Fact]
    public async Task UploadAsync_BlobStorageThrows_ThrowsInternalServiceException()
    {
        var blob = new StubAzureBlobStorage(throws: true);
        var adapter = new FilesAdapter(blob, NullLogger<FilesAdapter>.Instance);

        await Assert.ThrowsAsync<InternalServiceException>(() =>
            adapter.UploadAsync(_filePath, new MemoryStream(), CancellationToken.None));
    }

    // ── DownloadAsync ─────────────────────────────────────────────────────

    [Fact]
    public async Task DownloadAsync_DelegatesToBlobStorage()
    {
        var blob = new StubAzureBlobStorage();
        var adapter = new FilesAdapter(blob, NullLogger<FilesAdapter>.Instance);

        await adapter.DownloadAsync(_filePath, CancellationToken.None);

        Assert.True(blob.DownloadCalled);
    }

    [Fact]
    public async Task DownloadAsync_PassesContainerKeyAsDirectory()
    {
        var blob = new StubAzureBlobStorage();
        var adapter = new FilesAdapter(blob, NullLogger<FilesAdapter>.Instance);

        await adapter.DownloadAsync(_filePath, CancellationToken.None);

        Assert.Equal(_filePath.Directory, blob.LastContainerKey);
    }

    [Fact]
    public async Task DownloadAsync_PassesBlobNameAsFileGlobalId()
    {
        var blob = new StubAzureBlobStorage();
        var adapter = new FilesAdapter(blob, NullLogger<FilesAdapter>.Instance);

        await adapter.DownloadAsync(_filePath, CancellationToken.None);

        Assert.Equal(_filePath.FileGlobalId.ToString(), blob.LastBlobName);
    }

    [Fact]
    public async Task DownloadAsync_ReturnsStreamFromBlobStorage()
    {
        var expected = new MemoryStream([9, 8, 7]);
        var blob = new StubAzureBlobStorage(downloadResult: expected);
        var adapter = new FilesAdapter(blob, NullLogger<FilesAdapter>.Instance);

        var result = await adapter.DownloadAsync(_filePath, CancellationToken.None);

        Assert.Same(expected, result);
    }

    [Fact]
    public async Task DownloadAsync_BlobStorageThrows_ThrowsInternalServiceException()
    {
        var blob = new StubAzureBlobStorage(throws: true);
        var adapter = new FilesAdapter(blob, NullLogger<FilesAdapter>.Instance);

        await Assert.ThrowsAsync<InternalServiceException>(() =>
            adapter.DownloadAsync(_filePath, CancellationToken.None));
    }

    // ── DeleteAsync ───────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteAsync_DelegatesToBlobStorage()
    {
        var blob = new StubAzureBlobStorage();
        var adapter = new FilesAdapter(blob, NullLogger<FilesAdapter>.Instance);

        await adapter.DeleteAsync(_filePath, CancellationToken.None);

        Assert.True(blob.DeleteCalled);
    }

    [Fact]
    public async Task DeleteAsync_PassesContainerKeyAsDirectory()
    {
        var blob = new StubAzureBlobStorage();
        var adapter = new FilesAdapter(blob, NullLogger<FilesAdapter>.Instance);

        await adapter.DeleteAsync(_filePath, CancellationToken.None);

        Assert.Equal(_filePath.Directory, blob.LastContainerKey);
    }

    [Fact]
    public async Task DeleteAsync_PassesBlobNameAsFileGlobalId()
    {
        var blob = new StubAzureBlobStorage();
        var adapter = new FilesAdapter(blob, NullLogger<FilesAdapter>.Instance);

        await adapter.DeleteAsync(_filePath, CancellationToken.None);

        Assert.Equal(_filePath.FileGlobalId.ToString(), blob.LastBlobName);
    }

    [Fact]
    public async Task DeleteAsync_BlobStorageThrows_ThrowsInternalServiceException()
    {
        var blob = new StubAzureBlobStorage(throws: true);
        var adapter = new FilesAdapter(blob, NullLogger<FilesAdapter>.Instance);

        await Assert.ThrowsAsync<InternalServiceException>(() =>
            adapter.DeleteAsync(_filePath, CancellationToken.None));
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    private sealed class StubAzureBlobStorage(bool throws = false, Stream? downloadResult = null) : IAzureBlobStorage
    {
        public bool UploadCalled { get; private set; }
        public bool DownloadCalled { get; private set; }
        public bool DeleteCalled { get; private set; }
        public string? LastContainerKey { get; private set; }
        public string? LastBlobName { get; private set; }

        public Task EnsureContainerExistsAsync(string containerKey, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task UploadAsync(string containerKey, string blobName, Stream content, CancellationToken cancellationToken)
        {
            UploadCalled = true;
            LastContainerKey = containerKey;
            LastBlobName = blobName;
            if (throws) throw new InvalidOperationException("upload failed");
            return Task.CompletedTask;
        }

        public Task<Stream> DownloadAsync(string containerKey, string blobName, CancellationToken cancellationToken)
        {
            DownloadCalled = true;
            LastContainerKey = containerKey;
            LastBlobName = blobName;
            if (throws) throw new InvalidOperationException("download failed");
            return Task.FromResult(downloadResult ?? (Stream)new MemoryStream());
        }

        public Task DeleteAsync(string containerKey, string blobName, CancellationToken cancellationToken)
        {
            DeleteCalled = true;
            LastContainerKey = containerKey;
            LastBlobName = blobName;
            if (throws) throw new InvalidOperationException("delete failed");
            return Task.CompletedTask;
        }
    }
}
