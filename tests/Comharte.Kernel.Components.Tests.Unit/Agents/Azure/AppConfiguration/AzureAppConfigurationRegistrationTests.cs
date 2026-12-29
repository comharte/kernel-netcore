namespace Comharte.Kernel.Components.Tests.Unit.Agents.Azure.AppConfiguration;

public class AzureAppConfigurationRegistrationTests
{
    [Fact]
    public void AddAzureAppConfiguration_MissingConfigSection_DoesNotThrow()
    {
        var builder = Host.CreateApplicationBuilder();
        var ex = Record.Exception(() => { builder.AddAzureAppConfiguration(); });
        Assert.Null(ex);
    }

    [Fact]
    public void AddAzureAppConfiguration_MissingConfigSection_ReturnsHostBuilder()
    {
        var builder = Host.CreateApplicationBuilder();
        var result = builder.AddAzureAppConfiguration();
        Assert.Same(builder, result);
    }
}
