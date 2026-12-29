namespace Comharte.Kernel.Tests.Unit.Domain.Guards;

public class CodeGuardTests
{
    // ── Construction ───────────────────────────────────────────────────────

    [Fact]
    public void Constructor_ValidCode_DoesNotThrow()
    {
        var ex = Record.Exception(() => new CodeGuard("VALID-CODE"));
        Assert.Null(ex);
    }

    [Fact]
    public void Constructor_InvalidCode_ThrowsDomainException()
    {
        var ex = Assert.Throws<DomainException>(() => new CodeGuard("invalid code"));
        Assert.Equal("INVALID_CODE", ex.Code);
    }

    [Fact]
    public void Constructor_ExceedsMaxLength_ThrowsDomainException()
    {
        var original = CodeGuard.MaxLength;
        try
        {
            CodeGuard.MaxLength = 5;
            var ex = Assert.Throws<DomainException>(() => new CodeGuard("ABCDEF"));
            Assert.Equal("CODE_TOO_LONG_MAX", ex.Code);
        }
        finally
        {
            CodeGuard.MaxLength = original;
        }
    }

    [Fact]
    public void Constructor_ExactlyMaxLength_DoesNotThrow()
    {
        var ex = Record.Exception(() => new CodeGuard(new string('A', CodeGuard.MaxLength)));
        Assert.Null(ex);
    }

    // ── Implicit conversions ───────────────────────────────────────────────

    [Fact]
    public void ImplicitString_ReturnsValue()
    {
        CodeGuard guard = new("ABC-123");
        string value = guard;
        Assert.Equal("ABC-123", value);
    }

    [Fact]
    public void ImplicitFromString_CreatesGuard()
    {
        CodeGuard guard = "ABC-123";
        string value = guard;
        Assert.Equal("ABC-123", value);
    }

    // ── ThrowIfInvalid ─────────────────────────────────────────────────────

    [Fact]
    public void ThrowIfInvalid_ValidCode_DoesNotThrow()
    {
        var guard = new CodeGuard("VALID");
        var ex = Record.Exception(() => guard.ThrowIfInvalid());
        Assert.Null(ex);
    }
}
