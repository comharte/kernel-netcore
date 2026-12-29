namespace Comharte.Kernel.Tests.Unit.Domain.Guards;

public class GlobalIdGuardTests
{
    [Fact]
    public void Constructor_NonEmptyGuid_DoesNotThrow()
    {
        var ex = Record.Exception(() => new GlobalIdGuard(Guid.NewGuid()));
        Assert.Null(ex);
    }

    [Fact]
    public void Constructor_EmptyGuid_ThrowsDomainException()
    {
        var ex = Assert.Throws<DomainException>(() => new GlobalIdGuard(Guid.Empty));
        Assert.Equal("GLOBAL_ID_EMPTY", ex.Code);
    }

    [Fact]
    public void ImplicitGuid_ReturnsValue()
    {
        var id = Guid.NewGuid();
        GlobalIdGuard guard = new(id);
        Guid value = guard;
        Assert.Equal(id, value);
    }

    [Fact]
    public void ImplicitFromGuid_NonEmpty_CreatesGuard()
    {
        var id = Guid.NewGuid();
        GlobalIdGuard guard = id;
        Guid value = guard;
        Assert.Equal(id, value);
    }

    [Fact]
    public void ImplicitFromGuid_Empty_ThrowsDomainException()
    {
        var ex = Assert.Throws<DomainException>(() => { GlobalIdGuard guard = Guid.Empty; });
        Assert.Equal("GLOBAL_ID_EMPTY", ex.Code);
    }

    [Fact]
    public void ThrowIfInvalid_NonEmptyGuid_DoesNotThrow()
    {
        var guard = new GlobalIdGuard(Guid.NewGuid());
        var ex = Record.Exception(() => guard.ThrowIfInvalid());
        Assert.Null(ex);
    }
}
