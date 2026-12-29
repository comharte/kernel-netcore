namespace Comharte.Kernel.Components.Azure.BlobStorage;

internal class AzureBlobStorage : IAzureBlobStorage
{
    private readonly IAzureBlobStorageClients _clients;

    public AzureBlobStorage(AzureBlobStorageConfiguration configuration, IAzureIdentity identity)
    {
        _clients = configuration.IsEmpty()
            ? new AzureBlobStorageClientsNotConfigured()
            : new AzureBlobStorageClients(configuration, identity);
    }

    public Task EnsureContainerExistsAsync(string containerName, CancellationToken cancellationToken)
        => _clients.GetGlobalContainerClient(containerName).CreateIfNotExistsAsync(cancellationToken: cancellationToken);

    public Task UploadAsync(string containerKey, string blobName, Stream content, CancellationToken cancellationToken)
        => GetBlobClient(containerKey, blobName).UploadAsync(content, overwrite: true, cancellationToken);

    public async Task<Stream> DownloadAsync(string containerKey, string blobName, CancellationToken cancellationToken)
    {
        var response = await GetBlobClient(containerKey, blobName).DownloadStreamingAsync(cancellationToken: cancellationToken);
        return response.Value.Content;
    }

    public Task DeleteAsync(string containerKey, string blobName, CancellationToken cancellationToken)
        => GetBlobClient(containerKey, blobName).DeleteAsync(cancellationToken: cancellationToken);

    private BlobClient GetBlobClient(string containerKey, string blobName)
        => _clients.GetContainerClient(containerKey).GetBlobClient(blobName);
}