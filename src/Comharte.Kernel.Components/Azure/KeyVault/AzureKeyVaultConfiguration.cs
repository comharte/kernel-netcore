namespace Comharte.Kernel.Components.Azure.KeyVault;

public class AzureKeyVaultConfiguration : Dictionary<string, AzureKeyVaultConfiguration.KeyVaultModel>
{
    public static Dictionary<string, Func<AzureKeyVaultConfiguration, bool>> GetValidators()
        => new()
        {
            { "EMPTY_VAULT_KEY", config => config.Keys.All(key => !string.IsNullOrEmpty(key)) },
            { "EMPTY_VAULT_URI", config => config.Values.All(value => !string.IsNullOrEmpty(value.VaultUri)) }
        };

    public class KeyVaultModel
    {
        public string VaultUri { get; set; } = string.Empty;

        public List<string> Prefixes { get; set; } = [];
    }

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
            throw new ConfigurationException($"Azure KeyVault configuration is invalid. Failures: {string.Join(", ", failures)}");
        }
    }
}
