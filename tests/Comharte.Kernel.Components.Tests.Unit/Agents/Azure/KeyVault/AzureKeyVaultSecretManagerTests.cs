namespace Comharte.Kernel.Components.Tests.Unit.Agents.Azure.KeyVault;

public class AzureKeyVaultSecretManagerTests
{
    private static KeyVaultSecret Secret(string name) => new(name, "value");

    [Fact]
    public void GetKey_NoMatchingPrefix_ReturnsFullSecretName()
    {
        var manager = new AzureKeyVaultSecretManager(["MyApp--"]);
        var key = manager.GetKey(Secret("OtherApp--Setting"));
        Assert.Equal("OtherApp--Setting", key);
    }

    [Fact]
    public void GetKey_MatchingPrefix_StripsPrefix()
    {
        var manager = new AzureKeyVaultSecretManager(["MyApp--"]);
        var key = manager.GetKey(Secret("MyApp--Setting"));
        Assert.Equal("Setting", key);
    }

    [Fact]
    public void GetKey_MatchingPrefix_ReplacesDelimiterWithColon()
    {
        var manager = new AzureKeyVaultSecretManager(["MyApp--"]);
        var key = manager.GetKey(Secret("MyApp--Database--ConnectionString"));
        Assert.Equal("Database:ConnectionString", key);
    }

    [Fact]
    public void GetKey_PrefixWithoutTrailingDelimiter_IsNormalized()
    {
        var manager = new AzureKeyVaultSecretManager(["MyApp"]);
        var key = manager.GetKey(Secret("MyApp--Setting"));
        Assert.Equal("Setting", key);
    }

    [Fact]
    public void GetKey_PrefixMatchIsCaseInsensitive()
    {
        var manager = new AzureKeyVaultSecretManager(["myapp--"]);
        var key = manager.GetKey(Secret("MYAPP--Setting"));
        Assert.Equal("Setting", key);
    }

    [Fact]
    public void GetKey_MultipleMatchingPrefixes_ThrowsInternalServiceCriticalException()
    {
        var manager = new AzureKeyVaultSecretManager(["MyApp--", "MyApp--Sub--"]);
        var ex = Assert.Throws<InternalServiceCriticalException>(() => manager.GetKey(Secret("MyApp--Sub--Setting")));
        Assert.Contains("multiple prefixes", ex.Message);
    }

    [Fact]
    public void GetKey_EmptyPrefixList_ReturnsFullSecretName()
    {
        var manager = new AzureKeyVaultSecretManager([]);
        var key = manager.GetKey(Secret("Any--Secret"));
        Assert.Equal("Any--Secret", key);
    }

    [Fact]
    public void Constructor_StringOverload_NormalizesPrefix()
    {
        var manager = new AzureKeyVaultSecretManager("MyApp");
        var key = manager.GetKey(Secret("MyApp--Setting"));
        Assert.Equal("Setting", key);
    }
}
