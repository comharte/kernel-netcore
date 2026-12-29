namespace Comharte.Kernel.Components.Tests.Unit.Agents.Azure.Identity;

public class AzureIdentityCertificateSourceTests
{
    [Fact]
    public void Constructor_EmptyPath_ThrowsConfigurationException()
    {
        Assert.Throws<ConfigurationException>(() => new AzureIdentityCertificateSource(string.Empty));
    }

    [Fact]
    public void Constructor_WhitespacePath_ThrowsConfigurationException()
    {
        Assert.Throws<ConfigurationException>(() => new AzureIdentityCertificateSource("   "));
    }

    [Fact]
    public void GetCertificate_UnknownProvider_ThrowsConfigurationException()
    {
        var source = new AzureIdentityCertificateSource("Unknown|param");
        var ex = Assert.Throws<ConfigurationException>(() => source.GetCertificate(null));
        Assert.Contains("Unknown", ex.Message);
        Assert.Contains("not supported", ex.Message);
    }

    [Fact]
    public void GetCertificate_FileProvider_WrongParameterCount_ThrowsConfigurationException()
    {
        var source = new AzureIdentityCertificateSource("File|path1|extra");
        var ex = Assert.Throws<ConfigurationException>(() => source.GetCertificate(null));
        Assert.Contains("1 parameter", ex.Message);
    }

    [Fact]
    public void GetCertificate_KeyVaultProvider_WrongParameterCount_ThrowsConfigurationException()
    {
        var source = new AzureIdentityCertificateSource("KeyVault|only-one-param");
        var ex = Assert.Throws<ConfigurationException>(() => source.GetCertificate(null));
        Assert.Contains("2 parameters", ex.Message);
    }

    [Fact]
    public void GetCertificate_KeyVaultProvider_NullCredentials_ThrowsConfigurationException()
    {
        var source = new AzureIdentityCertificateSource("KeyVault|https://vault.azure.net|cert-name");
        var ex = Assert.Throws<ConfigurationException>(() => source.GetCertificate(null));
        Assert.Contains("default identity", ex.Message);
    }

    [Fact]
    public void GetCertificate_StoreProvider_InvalidStoreLocation_ThrowsConfigurationException()
    {
        var source = new AzureIdentityCertificateSource("Store|InvalidLocation|CN=Test");
        var ex = Assert.Throws<ConfigurationException>(() => source.GetCertificate(null));
        Assert.Contains("InvalidLocation", ex.Message);
        Assert.Contains("not valid", ex.Message);
    }
}
