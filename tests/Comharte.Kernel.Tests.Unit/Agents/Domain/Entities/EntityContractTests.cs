namespace Comharte.Kernel.Tests.Unit.Domain.Entities;

public class EntityContractTests
{
    private sealed class TestEntity : IHasId, IHasGlobalId, IHasUniqueCode, IHasAudit
    {
        public int Id { get; init; }
        public Guid GlobalId { get; init; } = Guid.NewGuid();
        public string UniqueCode { get; init; } = "TESTCODE";
        public Audit Audit { get; init; } = Audit.Empty;
    }

    // ── IHasId ────────────────────────────────────────────────────────────

    [Fact]
    public void IHasId_ExposesIntId()
    {
        IHasId entity = new TestEntity { Id = 42 };
        Assert.Equal(42, entity.Id);
    }

    // ── IHasGlobalId ──────────────────────────────────────────────────────

    [Fact]
    public void IHasGlobalId_ExposesGuid()
    {
        var guid = Guid.NewGuid();
        IHasGlobalId entity = new TestEntity { GlobalId = guid };
        Assert.Equal(guid, entity.GlobalId);
    }

    // ── IHasUniqueCode ────────────────────────────────────────────────────

    [Fact]
    public void IHasUniqueCode_ExposesString()
    {
        IHasUniqueCode entity = new TestEntity { UniqueCode = "MYCODE" };
        Assert.Equal("MYCODE", entity.UniqueCode);
    }

    // ── IHasAudit ─────────────────────────────────────────────────────────

    [Fact]
    public void IHasAudit_ExposesAudit()
    {
        var audit = Audit.Empty;
        IHasAudit entity = new TestEntity { Audit = audit };
        Assert.Same(audit, entity.Audit);
    }

    // ── Combined ──────────────────────────────────────────────────────────

    [Fact]
    public void TestEntity_ImplementsAllContracts()
    {
        var entity = new TestEntity();
        Assert.IsAssignableFrom<IHasId>(entity);
        Assert.IsAssignableFrom<IHasGlobalId>(entity);
        Assert.IsAssignableFrom<IHasUniqueCode>(entity);
        Assert.IsAssignableFrom<IHasAudit>(entity);
    }
}
