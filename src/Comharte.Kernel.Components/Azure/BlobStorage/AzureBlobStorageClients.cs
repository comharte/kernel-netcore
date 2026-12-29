namespace Comharte.Kernel.Components.Azure.BlobStorage;

internal interface IAzureBlobStorageClients
{
    BlobContainerClient GetContainerClient(string containerKey);

    BlobContainerClient GetGlobalContainerClient(string containerName);
}

internal class AzureBlobStorageClientsNotConfigured : IAzureBlobStorageClients
{
    public BlobContainerClient GetContainerClient(string containerKey)
        => throw new ConfigurationException("Azure Blob Storage configuration is not provided. Please configure Azure Blob Storage in the application configuration.");

    public BlobContainerClient GetGlobalContainerClient(string containerName)
        => throw new ConfigurationException("Azure Blob Storage configuration is not provided. Please configure Azure Blob Storage in the application configuration.");
}

internal class AzureBlobStorageClients : IAzureBlobStorageClients
{
    private readonly Dictionary<string, BlobContainerClient> _clients;
    private readonly string? _globalAccountUri;
    private readonly IAzureIdentity _identity;

    public AzureBlobStorageClients(AzureBlobStorageConfiguration configuration, IAzureIdentity identity)
    {
        if (configuration.IsEmpty())
        {
            throw new ConfigurationException("Azure Blob Storage configuration is empty. Configure GlobalAccountUri or at least one container.");
        }

        _globalAccountUri = configuration.GlobalAccountUri;
        _identity = identity;

        _clients = configuration.Containers.ToDictionary(
            c => c.Key,
            c => new BlobContainerClient(
                new Uri($"{c.Value.AccountUri.TrimEnd('/')}/{c.Value.ContainerName}"),
                identity.Credentials));
    }

    public BlobContainerClient GetContainerClient(string containerKey)
    {
        if (_clients.TryGetValue(containerKey, out var container))
        {
            return container;
        }

        return GetGlobalContainerClient(containerKey);
    }

    public BlobContainerClient GetGlobalContainerClient(string containerName)
    {
        if (string.IsNullOrEmpty(_globalAccountUri))
        {
            throw new ConfigurationException("GlobalAccountUri is not configured. Set GlobalAccountUri in Azure Blob Storage configuration to use EnsureContainerExistsAsync.");
        }

        return new BlobContainerClient(
            new Uri($"{_globalAccountUri.TrimEnd('/')}/{containerName}"),
            _identity.Credentials);
    }
}