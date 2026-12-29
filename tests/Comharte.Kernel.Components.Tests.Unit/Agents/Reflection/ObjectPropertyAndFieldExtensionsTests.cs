namespace Comharte.Kernel.Components.Tests.Unit.Agents.Reflection;

public class ObjectPropertyAndFieldExtensionsTests
{
    private class Fixture
    {
        public static string PublicField = "public-field";
#pragma warning disable CS0414 // field assigned but value never used — accessed via reflection
        private static string PrivateField = "private-field";
#pragma warning restore CS0414
        public const string ConstField = "const-field";
        public static string PublicProperty { get; } = "public-property";
        private static string PrivateProperty { get; } = "private-property";
        public int InstanceField = 0; // not static — should not be found
    }

    [Fact]
    public void TryGetStaticValue_PublicField_ReturnsTrueAndValue()
    {
        var found = typeof(Fixture).TryGetStaticValue(nameof(Fixture.PublicField), out var value);
        Assert.True(found);
        Assert.Equal("public-field", value);
    }

    [Fact]
    public void TryGetStaticValue_PrivateField_ReturnsTrueAndValue()
    {
        var found = typeof(Fixture).TryGetStaticValue("PrivateField", out var value);
        Assert.True(found);
        Assert.Equal("private-field", value);
    }

    [Fact]
    public void TryGetStaticValue_ConstField_ReturnsTrueAndValue()
    {
        var found = typeof(Fixture).TryGetStaticValue(nameof(Fixture.ConstField), out var value);
        Assert.True(found);
        Assert.Equal("const-field", value);
    }

    [Fact]
    public void TryGetStaticValue_PublicProperty_ReturnsTrueAndValue()
    {
        var found = typeof(Fixture).TryGetStaticValue(nameof(Fixture.PublicProperty), out var value);
        Assert.True(found);
        Assert.Equal("public-property", value);
    }

    [Fact]
    public void TryGetStaticValue_PrivateProperty_ReturnsTrueAndValue()
    {
        var found = typeof(Fixture).TryGetStaticValue("PrivateProperty", out var value);
        Assert.True(found);
        Assert.Equal("private-property", value);
    }

    [Fact]
    public void TryGetStaticValue_NonExistentMember_ReturnsFalse()
    {
        var found = typeof(Fixture).TryGetStaticValue("DoesNotExist", out var value);
        Assert.False(found);
        Assert.Null(value);
    }

    [Fact]
    public void TryGetStaticValue_InstanceField_ReturnsFalse()
    {
        // BindingFlags.Static means instance members are not found
        var found = typeof(Fixture).TryGetStaticValue(nameof(Fixture.InstanceField), out var value);
        Assert.False(found);
        Assert.Null(value);
    }
}
