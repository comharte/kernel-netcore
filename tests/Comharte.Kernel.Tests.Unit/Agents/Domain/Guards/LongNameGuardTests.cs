namespace Comharte.Kernel.Tests.Unit.Domain.Guards;

public class LongNameGuardTests
{
    [Fact]
    public void Constructor_ValidName_DoesNotThrow()
    {
        var ex = Record.Exception(() => new LongNameGuard("Hello World"));
        Assert.Null(ex);
    }

    [Fact]
    public void Constructor_EmptyName_ThrowsDomainException()
    {
        var ex = Assert.Throws<DomainException>(() => new LongNameGuard(string.Empty));
        Assert.Equal("NAME_EMPTY", ex.Code);
    }

    [Fact]
    public void Constructor_NullName_ThrowsDomainException()
    {
        var ex = Assert.Throws<DomainException>(() => new LongNameGuard(null!));
        Assert.Equal("NAME_EMPTY", ex.Code);
    }

    [Fact]
    public void Constructor_ExceedsMaxLength_ThrowsDomainException()
    {
        var ex = Assert.Throws<DomainException>(() => new LongNameGuard(new string('A', LongNameGuard.MaxLength + 1)));
        Assert.Equal("NAME_TOO_LONG_MAX", ex.Code);
    }

    [Fact]
    public void Constructor_ExactlyMaxLength_DoesNotThrow()
    {
        var ex = Record.Exception(() => new LongNameGuard(new string('A', LongNameGuard.MaxLength)));
        Assert.Null(ex);
    }

    [Fact]
    public void Constructor_BetweenNameGuardAndLongNameGuardLimit_DoesNotThrow()
    {
        // Length valid for LongNameGuard but would exceed NameGuard.MaxLength
        var ex = Record.Exception(() => new LongNameGuard(new string('A', NameGuard.MaxLength + 1)));
        Assert.Null(ex);
    }

    [Fact]
    public void ImplicitFromString_CreatesGuard()
    {
        LongNameGuard guard = "My Long Name";
        string value = guard;
        Assert.Equal("My Long Name", value);
    }
}
