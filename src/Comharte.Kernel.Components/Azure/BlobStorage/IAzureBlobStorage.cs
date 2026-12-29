namespace Comharte.Kernel.Components.Azure.BlobStorage;

public interface IAzureBlobStorage
{
    Task EnsureContainerExistsAsync(string containerName, CancellationToken cancellationToken);

    Task UploadAsync(string containerKey, string blobName, Stream content, CancellationToken cancellationToken);

    Task<Stream> DownloadAsync(string containerKey, string blobName, CancellationToken cancellationToken);

    Task DeleteAsync(string containerKey, string blobName, CancellationToken cancellationToken);
}
