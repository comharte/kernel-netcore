namespace Comharte.Kernel.Tests.Unit.Domain.Guards;

public class CodeValidationTests
{
    [Theory]
    [InlineData("ABC")]
    [InlineData("ABC123")]
    [InlineData("A1-B2.C3")]
    [InlineData("A")]
    [InlineData("0")]
    [InlineData("abc")]
    [InlineData("aBc-123")]
    public void IsValid_ValidInput_ReturnsTrue(string input)
        => Assert.True(CodeValidation.IsValid(input));

    [Theory]
    [InlineData("ABC DEF")]       // space
    [InlineData("ABC_DEF")]       // underscore
    [InlineData("ABC/DEF")]       // slash
    [InlineData("ABC@DEF")]       // at
    public void IsValid_InvalidCharacters_ReturnsFalse(string input)
        => Assert.False(CodeValidation.IsValid(input));

    [Fact]
    public void IsValid_EmptyString_ReturnsFalse()
        => Assert.False(CodeValidation.IsValid(string.Empty));

    [Fact]
    public void IsValid_Null_ReturnsFalse()
        => Assert.False(CodeValidation.IsValid(null!));
}
