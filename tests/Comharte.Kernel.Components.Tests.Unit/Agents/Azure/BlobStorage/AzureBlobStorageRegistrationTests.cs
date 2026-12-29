namespace Comharte.Kernel.Components.Tests.Unit.Agents.Azure.BlobStorage;

public class AzureBlobStorageRegistrationTests
{
    private static (ServiceCollection services, IConfiguration configuration) BuildServicesWithAzureIdentity()
    {
        var configuration = new ConfigurationBuilder().Build();
        var services = new ServiceCollection();
        services.AddAzureIdentity(configuration);
        return (services, configuration);
    }

    [Fact]
    public void AddAzureBlobStorage_MissingConfigSection_DoesNotThrow()
    {
        var (services, configuration) = BuildServicesWithAzureIdentity();

        var ex = Record.Exception(() => services.AddAzureBlobStorage(configuration));

        Assert.Null(ex);
    }

    [Fact]
    public void AddAzureBlobStorage_MissingConfigSection_ReturnsServiceCollection()
    {
        var (services, configuration) = BuildServicesWithAzureIdentity();

        var result = services.AddAzureBlobStorage(configuration);

        Assert.Same(services, result);
    }

    [Fact]
    public void AddAzureBlobStorage_MissingConfigSection_RegistersIAzureBlobStorage()
    {
        var (services, configuration) = BuildServicesWithAzureIdentity();

        services.AddAzureBlobStorage(configuration);

        Assert.Contains(services, d => d.ServiceType == typeof(IAzureBlobStorage));
    }

    [Fact]
    public void AddAzureBlobStorage_MissingAzureIdentity_ThrowsConfigurationException()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().Build();

        Assert.Throws<ConfigurationException>(() => services.AddAzureBlobStorage(configuration));
    }
}
