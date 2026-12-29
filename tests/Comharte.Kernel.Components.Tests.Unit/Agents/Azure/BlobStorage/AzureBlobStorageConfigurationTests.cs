namespace Comharte.Kernel.Components.Tests.Unit.Agents.Azure.BlobStorage;

public class AzureBlobStorageConfigurationTests
{
    private static AzureBlobStorageConfiguration BuildValid()
        => new()
        {
            Containers =
            {
                ["files"] = new AzureBlobStorageConfiguration.ContainerModel
                {
                    AccountUri = "https://account.blob.core.windows.net",
                    ContainerName = "files"
                }
            }
        };

    [Fact]
    public void Validate_ValidConfiguration_DoesNotThrow()
    {
        var config = BuildValid();
        var ex = Record.Exception(config.Validate);
        Assert.Null(ex);
    }

    [Fact]
    public void Validate_EmptyContainerKey_ThrowsConfigurationException()
    {
        var config = new AzureBlobStorageConfiguration
        {
            Containers =
            {
                [string.Empty] = new AzureBlobStorageConfiguration.ContainerModel
                {
                    AccountUri = "https://account.blob.core.windows.net",
                    ContainerName = "files"
                }
            }
        };
        var ex = Assert.Throws<ConfigurationException>(config.Validate);
        Assert.Contains("CONTAINER_KEY_EMPTY", ex.Message);
    }

    [Fact]
    public void Validate_EmptyAccountUri_ThrowsConfigurationException()
    {
        var config = new AzureBlobStorageConfiguration
        {
            Containers =
            {
                ["files"] = new AzureBlobStorageConfiguration.ContainerModel
                {
                    AccountUri = string.Empty,
                    ContainerName = "files"
                }
            }
        };
        var ex = Assert.Throws<ConfigurationException>(config.Validate);
        Assert.Contains("CONTAINER_EMPTY_ACCOUNT_URI", ex.Message);
    }

    [Fact]
    public void Validate_EmptyContainerName_ThrowsConfigurationException()
    {
        var config = new AzureBlobStorageConfiguration
        {
            Containers =
            {
                ["files"] = new AzureBlobStorageConfiguration.ContainerModel
                {
                    AccountUri = "https://account.blob.core.windows.net",
                    ContainerName = string.Empty
                }
            }
        };
        var ex = Assert.Throws<ConfigurationException>(config.Validate);
        Assert.Contains("CONTAINER_EMPTY_NAME", ex.Message);
    }

    [Fact]
    public void Validate_MultipleFailures_AllReportedInMessage()
    {
        var config = new AzureBlobStorageConfiguration
        {
            Containers =
            {
                [string.Empty] = new AzureBlobStorageConfiguration.ContainerModel
                {
                    AccountUri = string.Empty,
                    ContainerName = string.Empty
                }
            }
        };
        var ex = Assert.Throws<ConfigurationException>(config.Validate);
        Assert.Contains("CONTAINER_KEY_EMPTY", ex.Message);
        Assert.Contains("CONTAINER_EMPTY_ACCOUNT_URI", ex.Message);
        Assert.Contains("CONTAINER_EMPTY_NAME", ex.Message);
    }

    [Fact]
    public void Validate_MultipleValidContainers_DoesNotThrow()
    {
        var config = new AzureBlobStorageConfiguration
        {
            Containers =
            {
                ["files"] = new AzureBlobStorageConfiguration.ContainerModel
                {
                    AccountUri = "https://account.blob.core.windows.net",
                    ContainerName = "files"
                },
                ["images"] = new AzureBlobStorageConfiguration.ContainerModel
                {
                    AccountUri = "https://account.blob.core.windows.net",
                    ContainerName = "images"
                }
            }
        };
        var ex = Record.Exception(config.Validate);
        Assert.Null(ex);
    }

    [Fact]
    public void GetContainer_KnownKey_ReturnsContainerModel()
    {
        var config = BuildValid();
        var container = config.GetContainer("files");
        Assert.Equal("files", container.ContainerName);
    }

    [Fact]
    public void GetContainer_UnknownKey_ThrowsConfigurationException()
    {
        var config = BuildValid();
        Assert.Throws<ConfigurationException>(() => config.GetContainer("unknown"));
    }
}
