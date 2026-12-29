namespace Comharte.Kernel.Tests.Unit.Hosting.Endpoints.Middlewares;

public class MetadataMiddlewareExtensionsTests
{
    [Fact]
    public void MetadataConfiguration_DisabledByDefault()
    {
        Assert.False(EndpointConfiguration.DEFAULT.Metadata.IsEnabled);
    }

    [Fact]
    public void MetadataConfiguration_DefaultTitle_IsApi()
    {
        Assert.Equal("API", EndpointConfiguration.DEFAULT.Metadata.Title);
    }

    [Fact]
    public void MetadataConfiguration_DefaultVersion_IsV1()
    {
        Assert.Equal("v1", EndpointConfiguration.DEFAULT.Metadata.Version);
    }
}
