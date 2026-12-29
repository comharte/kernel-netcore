namespace Comharte.Kernel.Components.Tests.Unit.Agents.Azure.KeyVault;

public class AzureKeyVaultConfigurationTests
{
    private static AzureKeyVaultConfiguration BuildValid()
        => new()
        {
            ["primary"] = new AzureKeyVaultConfiguration.KeyVaultModel { VaultUri = "https://vault.azure.net/" }
        };

    [Fact]
    public void Validate_ValidConfiguration_DoesNotThrow()
    {
        var config = BuildValid();
        var ex = Record.Exception(config.Validate);
        Assert.Null(ex);
    }

    [Fact]
    public void Validate_EmptyVaultUri_ThrowsConfigurationException()
    {
        var config = new AzureKeyVaultConfiguration
        {
            ["primary"] = new AzureKeyVaultConfiguration.KeyVaultModel { VaultUri = string.Empty }
        };
        var ex = Assert.Throws<ConfigurationException>(config.Validate);
        Assert.Contains("EMPTY_VAULT_URI", ex.Message);
    }

    [Fact]
    public void Validate_EmptyKey_ThrowsConfigurationException()
    {
        var config = new AzureKeyVaultConfiguration
        {
            [string.Empty] = new AzureKeyVaultConfiguration.KeyVaultModel { VaultUri = "https://vault.azure.net/" }
        };
        var ex = Assert.Throws<ConfigurationException>(config.Validate);
        Assert.Contains("EMPTY_VAULT_KEY", ex.Message);
    }

    [Fact]
    public void Validate_MultipleFailures_AllReportedInMessage()
    {
        var config = new AzureKeyVaultConfiguration
        {
            [string.Empty] = new AzureKeyVaultConfiguration.KeyVaultModel { VaultUri = string.Empty }
        };
        var ex = Assert.Throws<ConfigurationException>(config.Validate);
        Assert.Contains("EMPTY_VAULT_KEY", ex.Message);
        Assert.Contains("EMPTY_VAULT_URI", ex.Message);
    }

    [Fact]
    public void Validate_MultipleValidEntries_DoesNotThrow()
    {
        var config = new AzureKeyVaultConfiguration
        {
            ["vault1"] = new AzureKeyVaultConfiguration.KeyVaultModel { VaultUri = "https://vault1.azure.net/" },
            ["vault2"] = new AzureKeyVaultConfiguration.KeyVaultModel { VaultUri = "https://vault2.azure.net/" },
        };
        var ex = Record.Exception(config.Validate);
        Assert.Null(ex);
    }
}
