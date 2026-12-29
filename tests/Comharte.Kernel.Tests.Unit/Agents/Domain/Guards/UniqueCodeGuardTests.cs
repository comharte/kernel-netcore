namespace Comharte.Kernel.Tests.Unit.Domain.Guards;

public class UniqueCodeGuardTests
{
    // ── Construction ───────────────────────────────────────────────────────

    [Fact]
    public void Constructor_ValidCode_DoesNotThrow()
    {
        var ex = Record.Exception(() => new UniqueCodeGuard("VALID-CODE", true));
        Assert.Null(ex);
    }

    [Fact]
    public void Constructor_InvalidCode_ThrowsDomainException()
    {
        var ex = Assert.Throws<DomainException>(() => new UniqueCodeGuard("invalid code", true));
        Assert.Equal("INVALID_CODE", ex.Code);
    }

    [Fact]
    public void Constructor_NotUnique_ThrowsDomainException()
    {
        var ex = Assert.Throws<DomainException>(() => new UniqueCodeGuard("VALID-CODE", isUnique: false));
        Assert.Equal("UNIQUE_CODE_ALREADY_EXISTS", ex.Code);
    }

    [Fact]
    public void Constructor_NotUnique_CheckedBeforeFormat()
    {
        // Uniqueness is checked before format/length
        var ex = Assert.Throws<DomainException>(() => new UniqueCodeGuard("invalid code", isUnique: false));
        Assert.Equal("UNIQUE_CODE_ALREADY_EXISTS", ex.Code);
    }

    [Fact]
    public void Constructor_ExceedsMaxLength_ThrowsDomainException()
    {
        var longCode = new string('A', CodeGuard.MaxLength + 1);
        var ex = Assert.Throws<DomainException>(() => new UniqueCodeGuard(longCode, true));
        Assert.Equal("CODE_TOO_LONG_MAX", ex.Code);
    }

    [Fact]
    public void Constructor_ExactlyMaxLength_DoesNotThrow()
    {
        var ex = Record.Exception(() => new UniqueCodeGuard(new string('A', CodeGuard.MaxLength), true));
        Assert.Null(ex);
    }

    // ── Implicit conversions ───────────────────────────────────────────────

    [Fact]
    public void ImplicitString_ReturnsValue()
    {
        UniqueCodeGuard guard = new("ABC-123", true);
        string value = guard;
        Assert.Equal("ABC-123", value);
    }

    [Fact]
    public void ImplicitFromTuple_UniqueTrue_CreatesGuard()
    {
        UniqueCodeGuard guard = ("ABC-123", true);
        string value = guard;
        Assert.Equal("ABC-123", value);
    }

    [Fact]
    public void ImplicitFromTuple_UniqueFalse_ThrowsDomainException()
    {
        var ex = Assert.Throws<DomainException>(() => { UniqueCodeGuard guard = ("ABC-123", false); });
        Assert.Equal("UNIQUE_CODE_ALREADY_EXISTS", ex.Code);
    }

    // ── MaxLength override ─────────────────────────────────────────────────

    [Fact]
    public void MaxLength_Override_EnforcesNewLimit()
    {
        var original = CodeGuard.MaxLength;
        try
        {
            CodeGuard.MaxLength = 5;
            var ex = Assert.Throws<DomainException>(() => new UniqueCodeGuard("ABCDEF", true));
            Assert.Equal("CODE_TOO_LONG_MAX", ex.Code);
        }
        finally
        {
            CodeGuard.MaxLength = original;
        }
    }

    // ── ThrowIfInvalid ─────────────────────────────────────────────────────

    [Fact]
    public void ThrowIfInvalid_ValidCode_DoesNotThrow()
    {
        var guard = new UniqueCodeGuard("VALID", true);
        var ex = Record.Exception(() => guard.ThrowIfInvalid());
        Assert.Null(ex);
    }
}
