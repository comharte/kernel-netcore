namespace Comharte.Kernel.Components.Tests.Unit.Agents.Azure.Identity;

public class AzureIdentityConfigurationTests
{
    private static AzureIdentityConfiguration BuildValid()
    {
        var config = new AzureIdentityConfiguration
        {
            ["Default"] = new AzureIdentityConfiguration.IdentityModel { AuthType = "Default" }
        };
        return config;
    }

    [Fact]
    public void Validate_ValidConfiguration_DoesNotThrow()
    {
        var config = BuildValid();
        var ex = Record.Exception(config.Validate);
        Assert.Null(ex);
    }

    [Fact]
    public void Validate_EmptyCollection_ThrowsConfigurationException()
    {
        var config = new AzureIdentityConfiguration();
        var ex = Assert.Throws<ConfigurationException>(config.Validate);
        Assert.Contains("EMPTY_IDENTITY_COLLECTION", ex.Message);
    }

    [Fact]
    public void Validate_MissingDefaultKey_ThrowsConfigurationException()
    {
        var config = new AzureIdentityConfiguration
        {
            ["Other"] = new AzureIdentityConfiguration.IdentityModel { AuthType = "Default" }
        };
        var ex = Assert.Throws<ConfigurationException>(config.Validate);
        Assert.Contains("MISSING_DEFAULT_CONFIGURATION", ex.Message);
    }

    [Fact]
    public void Validate_EmptyAuthType_ThrowsConfigurationException()
    {
        var config = new AzureIdentityConfiguration
        {
            ["Default"] = new AzureIdentityConfiguration.IdentityModel { AuthType = string.Empty }
        };
        var ex = Assert.Throws<ConfigurationException>(config.Validate);
        Assert.Contains("INVALID_AUTH_TYPE", ex.Message);
    }

    [Fact]
    public void Validate_MultipleFailures_AllReportedInMessage()
    {
        var config = new AzureIdentityConfiguration();
        var ex = Assert.Throws<ConfigurationException>(config.Validate);
        Assert.Contains("EMPTY_IDENTITY_COLLECTION", ex.Message);
        Assert.Contains("MISSING_DEFAULT_CONFIGURATION", ex.Message);
    }

    [Fact]
    public void GetDefaultIdentity_ReturnsDefaultEntry()
    {
        var config = BuildValid();
        var identity = config.GetDefaultIdentity();
        Assert.Equal("Default", identity.AuthType);
    }

    [Fact]
    public void GetAdditionalIdentities_ExcludesDefaultKey()
    {
        var config = BuildValid();
        config["secondary"] = new AzureIdentityConfiguration.IdentityModel { AuthType = "ManagedIdentity" };

        var additional = config.GetAdditionalIdentities().ToList();

        Assert.Single(additional);
        Assert.Equal("secondary", additional[0].Key);
    }

    [Fact]
    public void GetAdditionalIdentities_WhenOnlyDefault_ReturnsEmpty()
    {
        var config = BuildValid();
        Assert.Empty(config.GetAdditionalIdentities());
    }
}
