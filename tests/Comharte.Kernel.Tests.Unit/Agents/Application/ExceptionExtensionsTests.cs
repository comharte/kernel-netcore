namespace Comharte.Kernel.Tests.Unit.Application;

public class ExceptionExtensionsTests
{
    // ── IsTransactional — before SetTransactional ─────────────────────────

    [Fact]
    public void IsTransactional_NewException_ReturnsFalse()
    {
        var ex = new Exception();
        Assert.False(ex.IsTransactional());
    }

    [Fact]
    public void IsTransactional_ExceptionWithUnrelatedData_ReturnsFalse()
    {
        var ex = new Exception();
        ex.Data["SomeOtherKey"] = true;
        Assert.False(ex.IsTransactional());
    }

    // ── SetTransactional / IsTransactional ────────────────────────────────

    [Fact]
    public void IsTransactional_AfterSetTransactional_ReturnsTrue()
    {
        var ex = new Exception();
        ex.SetTransactional();
        Assert.True(ex.IsTransactional());
    }

    [Fact]
    public void SetTransactional_WorksOnDerivedExceptionTypes()
    {
        var ex = new InvalidOperationException();
        ex.SetTransactional();
        Assert.True(ex.IsTransactional());
    }

    [Fact]
    public void SetTransactional_CalledTwice_StillReturnsTrue()
    {
        var ex = new Exception();
        ex.SetTransactional();
        ex.SetTransactional();
        Assert.True(ex.IsTransactional());
    }

    // ── IsTransactional — edge cases ──────────────────────────────────────

    [Fact]
    public void IsTransactional_KeyPresentButValueNotBool_ReturnsFalse()
    {
        var ex = new Exception();
        ex.Data["IsTransactional"] = "true";
        Assert.False(ex.IsTransactional());
    }

    [Fact]
    public void IsTransactional_KeyPresentWithFalseValue_ReturnsFalse()
    {
        var ex = new Exception();
        ex.Data["IsTransactional"] = false;
        Assert.False(ex.IsTransactional());
    }
}
