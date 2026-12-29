namespace Comharte.Kernel.Components.Tests.Unit.Agents.Azure.KeyVault;

public class AzureKeyVaultRegistrationTests
{
    [Fact]
    public void AddAzureKeyVaultConfiguration_MissingConfigSection_DoesNotThrow()
    {
        var builder = Host.CreateApplicationBuilder();

        var ex = Record.Exception(() => { builder.AddAzureKeyVaultConfiguration(); });

        Assert.Null(ex);
    }

    [Fact]
    public void AddAzureKeyVaultConfiguration_MissingConfigSection_ReturnsHostBuilder()
    {
        var builder = Host.CreateApplicationBuilder();

        var result = builder.AddAzureKeyVaultConfiguration();

        Assert.Same(builder, result);
    }
}
