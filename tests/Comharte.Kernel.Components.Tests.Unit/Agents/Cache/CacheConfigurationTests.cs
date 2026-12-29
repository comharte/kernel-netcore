namespace Comharte.Kernel.Components.Tests.Unit.Agents.Cache;

public class CacheConfigurationTests
{
    [Fact]
    public void Validate_ValidConnectionString_DoesNotThrow()
    {
        var config = new CacheConfiguration { ConnectionString = "localhost:6379" };
        var ex = Record.Exception(config.Validate);
        Assert.Null(ex);
    }

    [Fact]
    public void Validate_EmptyConnectionString_ThrowsConfigurationException()
    {
        var config = new CacheConfiguration { ConnectionString = string.Empty };
        var ex = Assert.Throws<ConfigurationException>(config.Validate);
        Assert.Contains("EMPTY_CONNECTION_STRING", ex.Message);
    }

    [Fact]
    public void Validate_WhitespaceConnectionString_ThrowsConfigurationException()
    {
        var config = new CacheConfiguration { ConnectionString = "   " };
        var ex = Assert.Throws<ConfigurationException>(config.Validate);
        Assert.Contains("EMPTY_CONNECTION_STRING", ex.Message);
    }
}
