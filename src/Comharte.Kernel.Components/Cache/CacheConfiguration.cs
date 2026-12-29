namespace Comharte.Kernel.Components.Cache;

internal class CacheConfiguration
{
    public static Dictionary<string, Func<CacheConfiguration, bool>> GetValidators()
        => new()
        {
            { "EMPTY_CONNECTION_STRING", config => !string.IsNullOrWhiteSpace(config.ConnectionString) }
        };

    public string ConnectionString { get; set; } = string.Empty;

    public bool UseAzureCacheForRedis { get; set; }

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
            throw new ConfigurationException($"Cache configuration is invalid. Failures: {string.Join(", ", failures)}");
        }
    }
}
