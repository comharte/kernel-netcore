namespace Comharte.Kernel.Tests.Unit.Domain.Guards;

public class NameGuardTests
{
    [Fact]
    public void Constructor_ValidName_DoesNotThrow()
    {
        var ex = Record.Exception(() => new NameGuard("Hello World"));
        Assert.Null(ex);
    }

    [Fact]
    public void Constructor_EmptyName_ThrowsDomainException()
    {
        var ex = Assert.Throws<DomainException>(() => new NameGuard(string.Empty));
        Assert.Equal("NAME_EMPTY", ex.Code);
    }

    [Fact]
    public void Constructor_NullName_ThrowsDomainException()
    {
        var ex = Assert.Throws<DomainException>(() => new NameGuard(null!));
        Assert.Equal("NAME_EMPTY", ex.Code);
    }

    [Fact]
    public void Constructor_ExceedsMaxLength_ThrowsDomainException()
    {
        var ex = Assert.Throws<DomainException>(() => new NameGuard(new string('A', NameGuard.MaxLength + 1)));
        Assert.Equal("NAME_TOO_LONG_MAX", ex.Code);
    }

    [Fact]
    public void Constructor_ExactlyMaxLength_DoesNotThrow()
    {
        var ex = Record.Exception(() => new NameGuard(new string('A', NameGuard.MaxLength)));
        Assert.Null(ex);
    }

    [Fact]
    public void ImplicitString_ReturnsValue()
    {
        NameGuard guard = new("My Name");
        string value = guard;
        Assert.Equal("My Name", value);
    }

    [Fact]
    public void ImplicitFromString_CreatesGuard()
    {
        NameGuard guard = "My Name";
        string value = guard;
        Assert.Equal("My Name", value);
    }
}
