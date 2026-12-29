namespace Comharte.Kernel.Components.Azure.AppConfiguration;

internal class AzureAppConfigurationConfiguration
{
    public static Dictionary<string, Func<AzureAppConfigurationConfiguration, bool>> GetValidators()
        => new()
        {
            { "EMPTY_ENDPOINT", config => !string.IsNullOrWhiteSpace(config.Endpoint) }
        };

    public string Endpoint { get; set; } = string.Empty;

    public List<FilterConfiguration> Filters { get; set; } = [];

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
            throw new ConfigurationException($"Azure App Configuration is invalid. Failures: {string.Join(", ", failures)}");
        }
    }

    public class FilterConfiguration
    {
        /// <summary>
        /// Optional key prefix filter. Only keys starting with this prefix will be loaded.
        /// </summary>
        public string? Key { get; set; }

        /// <summary>
        /// Optional label filter. Only key-values with this label will be loaded.
        /// </summary>
        public string? Label { get; set; }
    }
}
