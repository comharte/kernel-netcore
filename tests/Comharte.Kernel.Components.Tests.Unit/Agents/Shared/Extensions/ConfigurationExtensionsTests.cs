
namespace Comharte.Kernel.Components.Tests.Unit.Agents.Shared.Extensions;

public class ConfigurationExtensionsTests
{
    private class SampleOptions
    {
        public string Name { get; set; } = string.Empty;
        public int Value { get; set; }
    }

    private static IConfiguration BuildConfig(Dictionary<string, string?> values)
        => new ConfigurationBuilder().AddInMemoryCollection(values).Build();

    [Fact]
    public void TryGetSectionValue_ReturnsTrue_WhenSectionExists()
    {
        var config = BuildConfig(new()
        {
            ["SampleOptions:Name"] = "Test",
            ["SampleOptions:Value"] = "42"
        });

        var result = config.TryGetSectionValue<SampleOptions>("SampleOptions", out var value);

        Assert.True(result);
        Assert.NotNull(value);
        Assert.Equal("Test", value.Name);
        Assert.Equal(42, value.Value);
    }

    [Fact]
    public void TryGetSectionValue_ReturnsFalse_WhenSectionMissing()
    {
        var config = BuildConfig([]);

        var result = config.TryGetSectionValue<SampleOptions>("SampleOptions", out var value);

        Assert.False(result);
        Assert.Null(value);
    }

    [Fact]
    public void GetRequiredSectionValue_ReturnsValue_WhenSectionExists()
    {
        var config = BuildConfig(new()
        {
            ["SampleOptions:Name"] = "Hello",
            ["SampleOptions:Value"] = "7"
        });

        var value = config.GetRequiredSectionValue<SampleOptions>("SampleOptions");

        Assert.Equal("Hello", value.Name);
        Assert.Equal(7, value.Value);
    }

    [Fact]
    public void GetRequiredSectionValue_Throws_WhenSectionMissing()
    {
        var config = BuildConfig([]);

        Assert.Throws<ArgumentException>(() => config.GetRequiredSectionValue<SampleOptions>("SampleOptions"));
    }

    [Fact]
    public void GetSectionValueOrDefault_ReturnsValue_WhenSectionPresent()
    {
        var config = BuildConfig(new()
        {
            ["SampleOptions:Name"] = "Found",
            ["SampleOptions:Value"] = "5"
        });

        var result = config.GetSectionValueOrDefault(new SampleOptions());

        Assert.Equal("Found", result.Name);
        Assert.Equal(5, result.Value);
    }

    [Fact]
    public void GetSectionValueOrDefault_ReturnsDefault_WhenSectionAbsent()
    {
        var config = BuildConfig([]);
        var defaultValue = new SampleOptions { Name = "default", Value = 99 };

        var result = config.GetSectionValueOrDefault(defaultValue);

        Assert.Same(defaultValue, result);
    }

    private class SampleOptionsConfiguration
    {
        public string Name { get; set; } = string.Empty;
    }

    [Fact]
    public void TryGetSectionValue_UsesTypeNameWithoutConfigurationSuffix_WhenSuffixPresent()
    {
        var config = BuildConfig(new()
        {
            ["SampleOptions:Name"] = "stripped"
        });

        var result = config.TryGetSectionValue<SampleOptionsConfiguration>(out var value);

        Assert.True(result);
        Assert.Equal("stripped", value!.Name);
    }
}
