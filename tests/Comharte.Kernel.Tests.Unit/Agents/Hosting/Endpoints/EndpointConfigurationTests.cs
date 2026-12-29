namespace Comharte.Kernel.Tests.Unit.Hosting.Endpoints;

public class EndpointConfigurationTests
{
    // ── DEFAULT instance ──────────────────────────────────────────────────

    [Fact]
    public void Default_Authentication_HasEmptyBearerDictionary()
    {
        Assert.Empty(EndpointConfiguration.DEFAULT.Authentication.Bearer);
    }

    [Fact]
    public void Default_SystemEndpoints_PingEnabled()
    {
        Assert.True(EndpointConfiguration.DEFAULT.SystemEndpoints.PingEnabled);
    }

    [Fact]
    public void Default_SystemEndpoints_HealthCheckEnabled()
    {
        Assert.True(EndpointConfiguration.DEFAULT.SystemEndpoints.HealthCheckEnabled);
    }

    [Fact]
    public void Default_SystemEndpoints_VersionDisabled()
    {
        Assert.False(EndpointConfiguration.DEFAULT.SystemEndpoints.VersionEnabled);
    }

    [Fact]
    public void Default_Cors_IsDisabled()
    {
        Assert.False(EndpointConfiguration.DEFAULT.Cors.IsEnabled);
    }

    [Fact]
    public void Default_Metadata_IsDisabled()
    {
        Assert.False(EndpointConfiguration.DEFAULT.Metadata.IsEnabled);
    }

    // ── CorsConfiguration ─────────────────────────────────────────────────

    [Fact]
    public void Cors_AllowAnyOrigin_FalseByDefault()
    {
        var cors = new EndpointConfiguration.CorsConfiguration();

        Assert.False(cors.AllowAnyOrigin);
    }

    [Fact]
    public void Cors_AllowAnyOrigin_TrueWhenWildcardPresent()
    {
        var cors = new EndpointConfiguration.CorsConfiguration { AllowedOrigins = ["*"] };

        Assert.True(cors.AllowAnyOrigin);
    }

    [Fact]
    public void Cors_AllowAnyMethod_TrueWhenWildcardPresent()
    {
        var cors = new EndpointConfiguration.CorsConfiguration { AllowedMethods = ["*"] };

        Assert.True(cors.AllowAnyMethod);
    }

    [Fact]
    public void Cors_AllowAnyHeader_TrueWhenWildcardPresent()
    {
        var cors = new EndpointConfiguration.CorsConfiguration { AllowedHeaders = ["*"] };

        Assert.True(cors.AllowAnyHeader);
    }

    [Fact]
    public void Default_SystemEndpoints_AllowAnonymous_DefaultsToTrue()
    {
        Assert.True(EndpointConfiguration.DEFAULT.SystemEndpoints.AllowAnonymous);
    }

    // ── MetadataConfiguration ─────────────────────────────────────────────

    [Fact]
    public void Metadata_DefaultTitle_IsApi()
    {
        var metadata = new EndpointConfiguration.MetadataConfiguration();

        Assert.Equal("API", metadata.Title);
    }

    [Fact]
    public void Metadata_DefaultVersion_IsV1()
    {
        var metadata = new EndpointConfiguration.MetadataConfiguration();

        Assert.Equal("v1", metadata.Version);
    }
}
