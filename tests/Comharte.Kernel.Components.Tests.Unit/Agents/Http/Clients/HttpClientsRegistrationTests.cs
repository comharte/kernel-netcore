namespace Comharte.Kernel.Components.Tests.Unit.Agents.Http.Clients;

public class HttpClientsRegistrationTests
{
    private static IConfiguration EmptyConfig()
        => new ConfigurationBuilder().Build();

    private static IConfiguration ConfigWithClients(Dictionary<string, string?> values)
        => new ConfigurationBuilder().AddInMemoryCollection(values).Build();

    [Fact]
    public void AddHttpClients_DoesNotThrow_WhenConfigSectionAbsent()
    {
        var services = new ServiceCollection();

        var exception = Record.Exception(() => services.AddHttpClients(EmptyConfig()));

        Assert.Null(exception);
    }

    [Fact]
    public void AddHttpClients_RegistersEmptyConfiguration_WhenSectionAbsent()
    {
        var services = new ServiceCollection();

        services.AddHttpClients(EmptyConfig());
        var provider = services.BuildServiceProvider();

        var config = provider.GetRequiredService<HttpClientsConfiguration>();
        Assert.Empty(config);
    }

    [Fact]
    public void AddHttpClients_RegistersIHttpClientFactory_WhenConfigSectionAbsent()
    {
        var services = new ServiceCollection();

        services.AddHttpClients(EmptyConfig());
        var provider = services.BuildServiceProvider();

        var factory = provider.GetService<IHttpClientFactory>();
        Assert.NotNull(factory);
    }

    [Fact]
    public void AddHttpClients_Throws_WhenCalledTwice()
    {
        var services = new ServiceCollection();
        services.AddHttpClients(EmptyConfig());

        Assert.Throws<ConfigurationException>(() => services.AddHttpClients(EmptyConfig()));
    }

    [Fact]
    public void AddHttpClients_RegistersNamedHttpClient_WhenConfigPresent()
    {
        var services = new ServiceCollection();
        var config = ConfigWithClients(new()
        {
            ["HttpClients:payments-api:BaseAddress"] = "https://payments.internal/",
            ["HttpClients:payments-api:Scope"] = "payments",
            ["HttpClients:payments-api:Route"] = "/api/v1"
        });

        services.AddHttpClients(config);
        var provider = services.BuildServiceProvider();

        var factory = provider.GetRequiredService<IHttpClientFactory>();
        var client = factory.CreateClient("payments-api");
        Assert.NotNull(client);
        Assert.Equal(new Uri("https://payments.internal/"), client.BaseAddress);
    }

    [Fact]
    public void AddHttpClients_RegistersConfiguration_WhenConfigPresent()
    {
        var services = new ServiceCollection();
        var config = ConfigWithClients(new()
        {
            ["HttpClients:my-api:BaseAddress"] = "https://example.com/",
            ["HttpClients:my-api:Scope"] = "api"
        });

        services.AddHttpClients(config);
        var provider = services.BuildServiceProvider();

        var clientsConfig = provider.GetRequiredService<HttpClientsConfiguration>();
        Assert.Single(clientsConfig);
        Assert.True(clientsConfig.ContainsKey("my-api"));
    }
}
