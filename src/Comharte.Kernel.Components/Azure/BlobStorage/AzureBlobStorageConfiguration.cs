namespace Comharte.Kernel.Components.Azure.BlobStorage;

internal class AzureBlobStorageConfiguration
{
    public static Dictionary<string, Func<AzureBlobStorageConfiguration, bool>> GetValidators()
        => new()
        {
            { "CONTAINER_KEY_EMPTY", config => config.Containers.All(c => !string.IsNullOrEmpty(c.Key)) },
            { "CONTAINER_EMPTY_ACCOUNT_URI", config => config.Containers.All(c => !string.IsNullOrEmpty(c.Value.AccountUri)) },
            { "CONTAINER_EMPTY_NAME", config => config.Containers.All(c => !string.IsNullOrEmpty(c.Value.ContainerName)) }
        };

    public class ContainerModel
    {
        public string AccountUri { get; set; } = string.Empty;

        public string ContainerName { get; set; } = string.Empty;
    }

    public string? GlobalAccountUri { get; set; }

    public Dictionary<string, ContainerModel> Containers { get; set; } = [];

    public void Validate()
    {
        var failures = new List<string>();

        foreach (var validator in GetValidators())
        {
            if (!validator.Value(this))
            {
                failures.Add(validator.Key);
            }
        }

        if (failures.Count > 0)
        {
            throw new ConfigurationException($"Azure Blob Storage configuration is invalid. Failures: {string.Join(", ", failures)}");
        }
    }

    public bool IsEmpty()
        => Containers.Count == 0 && string.IsNullOrEmpty(GlobalAccountUri);

    public ContainerModel GetContainer(string key)
        => Containers.SingleOrDefault(c => c.Key.Equals(key)).Value
        ?? throw new ConfigurationException($"Container with key '{key}' not found.");
}
