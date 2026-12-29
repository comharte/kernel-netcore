namespace Comharte.Kernel.Tests.Unit.Domain.Entities;

public class AuditTests
{
    private static readonly DateTime _now = new(2026, 1, 1, 12, 0, 0);
    private static readonly DateTime _later = new(2026, 6, 1, 12, 0, 0);

    private static IAuditContext Context(string by, DateTime at) => new StubAuditContext(by, at);

    // ── Initial state ─────────────────────────────────────────────────────

    [Fact]
    public void NewAudit_IsDeleted_IsFalse()
    {
        Assert.False(Audit.Empty.IsDeleted);
    }

    [Fact]
    public void NewAudit_Strings_AreEmpty()
    {
        var audit = Audit.Empty;
        Assert.Equal(string.Empty, audit.CreatedBy);
        Assert.Equal(string.Empty, audit.ModifiedBy);
    }

    [Fact]
    public void NewAudit_Dates_AreMinValue()
    {
        var audit = Audit.Empty;
        Assert.Equal(DateTime.MinValue, audit.CreatedAt);
        Assert.Equal(DateTime.MinValue, audit.ModifiedAt);
    }

    // ── Created ───────────────────────────────────────────────────────────

    [Fact]
    public void Created_SetsCreatedByAndAt()
    {
        var audit = Context("alice", _now).Created();
        Assert.Equal("alice", audit.CreatedBy);
        Assert.Equal(_now, audit.CreatedAt);
    }

    [Fact]
    public void Created_SetsModifiedToSameValues()
    {
        var audit = Context("alice", _now).Created();
        Assert.Equal("alice", audit.ModifiedBy);
        Assert.Equal(_now, audit.ModifiedAt);
    }

    [Fact]
    public void Created_DoesNotSetIsDeleted()
    {
        var audit = Context("alice", _now).Created();
        Assert.False(audit.IsDeleted);
    }

    // ── Modified ──────────────────────────────────────────────────────────

    [Fact]
    public void Modified_UpdatesModifiedByAndAt()
    {
        var audit = Context("alice", _now).Created();
        audit.Modified(Context("bob", _later));
        Assert.Equal("bob", audit.ModifiedBy);
        Assert.Equal(_later, audit.ModifiedAt);
    }

    [Fact]
    public void Modified_DoesNotChangeCreated()
    {
        var audit = Context("alice", _now).Created();
        audit.Modified(Context("bob", _later));
        Assert.Equal("alice", audit.CreatedBy);
        Assert.Equal(_now, audit.CreatedAt);
    }

    [Fact]
    public void Modified_DoesNotSetIsDeleted()
    {
        var audit = Context("alice", _now).Created();
        audit.Modified(Context("bob", _later));
        Assert.False(audit.IsDeleted);
    }

    // ── Deleted ───────────────────────────────────────────────────────────

    [Fact]
    public void Deleted_SetsIsDeleted()
    {
        var audit = Context("alice", _now).Created();
        audit.Deleted(Context("bob", _later));
        Assert.True(audit.IsDeleted);
    }

    [Fact]
    public void Deleted_UpdatesModifiedByAndAt()
    {
        var audit = Context("alice", _now).Created();
        audit.Deleted(Context("bob", _later));
        Assert.Equal("bob", audit.ModifiedBy);
        Assert.Equal(_later, audit.ModifiedAt);
    }

    [Fact]
    public void Deleted_DoesNotChangeCreated()
    {
        var audit = Context("alice", _now).Created();
        audit.Deleted(Context("bob", _later));
        Assert.Equal("alice", audit.CreatedBy);
        Assert.Equal(_now, audit.CreatedAt);
    }

    [Fact]
    public void Deleted_ThenModified_IsDeletedRemainsTrue()
    {
        var audit = Context("alice", _now).Created();
        audit.Deleted(Context("bob", _later));
        audit.Modified(Context("charlie", _later));
        Assert.True(audit.IsDeleted);
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    private sealed record StubAuditContext(string By, DateTime At) : IAuditContext;
}
