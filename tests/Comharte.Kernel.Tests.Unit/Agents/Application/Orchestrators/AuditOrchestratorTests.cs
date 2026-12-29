using Comharte.Kernel.Components.Time;

namespace Comharte.Kernel.Tests.Unit.Application.Orchestrators;

public class AuditOrchestratorTests
{
    private static readonly DateTime _executionDate = new(2026, 1, 1, 12, 0, 0);

    // ── Created entities ──────────────────────────────────────────────────

    [Fact]
    public void OnExecutionComplete_CreatedAggregateRoot_CallsOnCreate()
    {
        var entity = new TestAggregate();
        var orchestrator = Make(StubTracker.WithCreated(entity));

        orchestrator.OnExecutionComplete(_executionDate);

        Assert.Equal(_executionDate, entity.CreatedAt);
    }

    [Fact]
    public void OnExecutionComplete_CreatedAggregateRoot_UsesIdentityGlobalId()
    {
        var entity = new TestAggregate();
        var orchestrator = Make(StubTracker.WithCreated(entity));

        orchestrator.OnExecutionComplete(_executionDate);

        Assert.Equal(Identity.SYSTEM.GlobalId.ToString(), entity.CreatedBy);
    }

    [Fact]
    public void OnExecutionComplete_CreatedEntityWithAudit_CallsAuditCreated()
    {
        var entity = new TestAuditEntity();
        var orchestrator = Make(StubTracker.WithCreated(entity));

        orchestrator.OnExecutionComplete(_executionDate);

        Assert.Equal(_executionDate, entity.Audit.CreatedAt);
        Assert.Equal(_executionDate, entity.Audit.ModifiedAt);
    }

    // ── Modified entities ─────────────────────────────────────────────────

    [Fact]
    public void OnExecutionComplete_ModifiedAggregateRoot_CallsOnModify()
    {
        var entity = new TestAggregate();
        var orchestrator = Make(StubTracker.WithModified(entity));

        orchestrator.OnExecutionComplete(_executionDate);

        Assert.Equal(_executionDate, entity.ModifiedAt);
    }

    [Fact]
    public void OnExecutionComplete_ModifiedEntityWithAudit_CallsAuditModified()
    {
        var entity = new TestAuditEntity();
        var orchestrator = Make(StubTracker.WithModified(entity));

        orchestrator.OnExecutionComplete(_executionDate);

        Assert.Equal(_executionDate, entity.Audit.ModifiedAt);
    }

    // ── Deleted entities ──────────────────────────────────────────────────

    [Fact]
    public void OnExecutionComplete_DeletedAggregateRoot_CallsOnDelete()
    {
        var entity = new TestAggregate();
        var orchestrator = Make(StubTracker.WithDeleted(entity));

        orchestrator.OnExecutionComplete(_executionDate);

        Assert.True(entity.DeletedCalled);
    }

    [Fact]
    public void OnExecutionComplete_DeletedEntityWithAudit_SetsIsDeleted()
    {
        var entity = new TestAuditEntity();
        var orchestrator = Make(StubTracker.WithDeleted(entity));

        orchestrator.OnExecutionComplete(_executionDate);

        Assert.True(entity.Audit.IsDeleted);
    }

    // ── Entity implements both IAggregateRoot and IHasAudit ───────────────

    [Fact]
    public void OnExecutionComplete_CreatedEntity_ImplementsBoth_CallsBothCallbacks()
    {
        var entity = new TestAggregateWithAudit();
        var orchestrator = Make(StubTracker.WithCreated(entity));

        orchestrator.OnExecutionComplete(_executionDate);

        Assert.Equal(_executionDate, entity.CreatedAt);
        Assert.Equal(_executionDate, entity.Audit.CreatedAt);
    }

    // ── No entities ───────────────────────────────────────────────────────

    [Fact]
    public void OnExecutionComplete_NoEntities_DoesNotThrow()
    {
        var ex = Record.Exception(() => Make(StubTracker.Empty()).OnExecutionComplete(_executionDate));

        Assert.Null(ex);
    }

    // ── BeforeExecution ───────────────────────────────────────────────────

    [Fact]
    public void BeforeExecution_SetsContext_WithIdentityGlobalId()
    {
        var provider = new StubAuditContextProvider();
        new AuditOrchestrator(StubTracker.Empty(), Identity.SYSTEM, provider, new StubTimeService(_executionDate)).BeforeExecution();

        Assert.Equal(Identity.SYSTEM.GlobalId.ToString(), provider.GetCurrent().By);
    }

    [Fact]
    public void BeforeExecution_SetsContext_WithExecutionDate()
    {
        var provider = new StubAuditContextProvider();
        new AuditOrchestrator(StubTracker.Empty(), Identity.SYSTEM, provider, new StubTimeService(_executionDate)).BeforeExecution();

        Assert.Equal(_executionDate, provider.GetCurrent().At);
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    private static AuditOrchestrator Make(IEntityTracker tracker)
    {
        var provider = new StubAuditContextProvider();
        var orchestrator = new AuditOrchestrator(tracker, Identity.SYSTEM, provider, new StubTimeService(_executionDate));
        orchestrator.BeforeExecution();
        return orchestrator;
    }

    private sealed class StubTimeService(DateTime date) : ITimeService
    {
        public DateTime SystemDate() => date;
        public DateTimeOffset SystemDateOffset() => date;
    }

    private sealed class StubAuditContextProvider : IApplicationAuditContextProvider
    {
        private IApplicationAuditContext? _current;
        public void SetCurrent(IApplicationAuditContext context) => _current = context;
        public IApplicationAuditContext GetCurrent() => _current!;
    }

    private sealed class TestAggregate : AggregateRoot
    {
        public string? CreatedBy { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime ModifiedAt { get; private set; }
        public bool DeletedCalled { get; private set; }

        public override void OnCreate(string createdBy, DateTime createdAt)
        {
            CreatedBy = createdBy;
            CreatedAt = createdAt;
        }

        public override void OnModify(string modifiedBy, DateTime modifiedAt) => ModifiedAt = modifiedAt;
        public override void OnDelete(string modifiedBy, DateTime modifiedAt) => DeletedCalled = true;
    }

    private sealed class TestAuditEntity : IHasAudit
    {
        public Audit Audit { get; } = Audit.Empty;
    }

    private sealed class TestAggregateWithAudit : AggregateRoot, IHasAudit
    {
        public Audit Audit { get; } = Audit.Empty;
        public DateTime CreatedAt { get; private set; }

        public override void OnCreate(string createdBy, DateTime createdAt) => CreatedAt = createdAt;
    }

    private sealed class StubTracker : IEntityTracker
    {
        private readonly List<object> _created;
        private readonly List<object> _modified;
        private readonly List<object> _deleted;

        private StubTracker(List<object> created, List<object> modified, List<object> deleted)
        {
            _created = created;
            _modified = modified;
            _deleted = deleted;
        }

        public static StubTracker Empty() => new([], [], []);
        public static StubTracker WithCreated(object entity) => new([entity], [], []);
        public static StubTracker WithModified(object entity) => new([], [entity], []);
        public static StubTracker WithDeleted(object entity) => new([], [], [entity]);

        public void TrackEntity(object entity) { }
        public IEnumerable<object> GetCreatedEntities() => _created;
        public IEnumerable<object> GetModifiedEntities() => _modified;
        public IEnumerable<object> GetDeletedEntities() => _deleted;
        public IEnumerable<T> GetTrackedEntities<T>() where T : class => _created.Concat(_modified).Concat(_deleted).OfType<T>();
    }
}
