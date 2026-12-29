namespace Comharte.Kernel.Components.Tests.Unit.Agents.Azure.AppConfiguration;

public class AzureAppConfigurationConfigurationTests
{
    [Fact]
    public void Validate_ValidConfiguration_DoesNotThrow()
    {
        var config = new AzureAppConfigurationConfiguration { Endpoint = "https://my-store.azconfig.io" };
        var ex = Record.Exception(config.Validate);
        Assert.Null(ex);
    }

    [Fact]
    public void Validate_EmptyEndpoint_ThrowsConfigurationException()
    {
        var config = new AzureAppConfigurationConfiguration { Endpoint = string.Empty };
        var ex = Assert.Throws<ConfigurationException>(config.Validate);
        Assert.Contains("EMPTY_ENDPOINT", ex.Message);
    }

    [Fact]
    public void Validate_WhitespaceEndpoint_ThrowsConfigurationException()
    {
        var config = new AzureAppConfigurationConfiguration { Endpoint = "   " };
        var ex = Assert.Throws<ConfigurationException>(config.Validate);
        Assert.Contains("EMPTY_ENDPOINT", ex.Message);
    }

    [Fact]
    public void Validate_WithFilters_DoesNotThrow()
    {
        var config = new AzureAppConfigurationConfiguration
        {
            Endpoint = "https://my-store.azconfig.io",
            Filters =
            [
                new AzureAppConfigurationConfiguration.FilterConfiguration { Key = "MyApp", Label = "Production" }
            ]
        };
        var ex = Record.Exception(config.Validate);
        Assert.Null(ex);
    }
}
