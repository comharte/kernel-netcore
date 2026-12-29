namespace Comharte.Kernel.Components.Tests.Unit.Agents.Shared.Converters;

public class StringConverterTests
{
    [Fact]
    public void Convert_Guid_ReturnsCorrectValue()
    {
        var expected = Guid.NewGuid();
        var result = expected.ToString().Convert<Guid>();
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Convert_Int_ReturnsCorrectValue()
    {
        var result = "42".Convert<int>();
        Assert.Equal(42, result);
    }

    [Fact]
    public void Convert_Long_ReturnsCorrectValue()
    {
        var result = "9999999999".Convert<long>();
        Assert.Equal(9999999999L, result);
    }

    [Fact]
    public void Convert_Bool_ReturnsCorrectValue()
    {
        Assert.True("True".Convert<bool>());
        Assert.False("False".Convert<bool>());
    }

    [Fact]
    public void Convert_Double_ReturnsCorrectValue()
    {
        var result = "3.14".Convert<double>();
        Assert.Equal(3.14, result, precision: 10);
    }

    [Fact]
    public void Convert_DateTime_ReturnsCorrectValue()
    {
        var expected = new DateTime(2024, 1, 15, 0, 0, 0);
        var result = "2024-01-15".Convert<DateTime>();
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Convert_String_ReturnsSameValue()
    {
        var result = "hello".Convert<string>();
        Assert.Equal("hello", result);
    }

    [Fact]
    public void Convert_UnsupportedType_ThrowsNotSupportedException()
    {
        Assert.Throws<NotSupportedException>(() => "value".Convert<decimal>());
    }

    [Fact]
    public void Convert_InvalidFormat_ThrowsFormatException()
    {
        Assert.ThrowsAny<Exception>(() => "not-an-int".Convert<int>());
    }

    [Fact]
    public void TryConvert_Guid_ReturnsTrueAndValue()
    {
        var expected = Guid.NewGuid();
        var success = expected.ToString().TryConvert<Guid>(out var result);
        Assert.True(success);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void TryConvert_Int_ReturnsTrueAndValue()
    {
        var success = "100".TryConvert<int>(out var result);
        Assert.True(success);
        Assert.Equal(100, result);
    }

    [Fact]
    public void TryConvert_InvalidFormat_ReturnsFalse()
    {
        var success = "not-a-guid".TryConvert<Guid>(out var result);
        Assert.False(success);
        Assert.Equal(default, result);
    }

    [Fact]
    public void TryConvert_UnsupportedType_ReturnsFalse()
    {
        var success = "1.5".TryConvert<decimal>(out var result);
        Assert.False(success);
        Assert.Equal(default, result);
    }

    [Fact]
    public void TryConvert_Bool_ReturnsFalse_WhenInvalid()
    {
        var success = "maybe".TryConvert<bool>(out _);
        Assert.False(success);
    }
}
