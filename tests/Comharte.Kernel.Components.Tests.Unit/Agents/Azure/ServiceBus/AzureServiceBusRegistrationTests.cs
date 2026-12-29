namespace Comharte.Kernel.Components.Tests.Unit.Agents.Azure.ServiceBus;

public class AzureServiceBusRegistrationTests
{
    private static (ServiceCollection services, IConfiguration config) BuildServicesWithAzureIdentity()
    {
        var config = new ConfigurationBuilder().Build();
        var services = new ServiceCollection();
        services.AddAzureIdentity(config);
        return (services, config);
    }

    [Fact]
    public void AddAzureServiceBus_MissingConfigSection_DoesNotThrow()
    {
        var (services, config) = BuildServicesWithAzureIdentity();
        var ex = Record.Exception(() => { services.AddAzureServiceBus(config); });
        Assert.Null(ex);
    }

    [Fact]
    public void AddAzureServiceBus_MissingConfigSection_ReturnsServiceCollection()
    {
        var (services, config) = BuildServicesWithAzureIdentity();
        var result = services.AddAzureServiceBus(config);
        Assert.Same(services, result);
    }

    [Fact]
    public void AddAzureServiceBus_MissingAzureIdentity_ThrowsConfigurationException()
    {
        var services = new ServiceCollection();
        var config = new ConfigurationBuilder().Build();
        Assert.Throws<ConfigurationException>(() => services.AddAzureServiceBus(config));
    }
}
