namespace Comharte.Kernel.Application.Orchestrators;

internal interface IAuditOrchestrator
{
    public IApplicationAuditContext BeforeExecution();

    public void OnExecutionComplete(DateTime executionDate);
}

internal sealed class AuditOrchestrator : IAuditOrchestrator
{
    private readonly IEntityTracker _entityTracker;

    private readonly IIdentity _identity;

    private readonly IApplicationAuditContextProvider _auditContextProvider;

    private readonly ITimeService _time;

    public AuditOrchestrator(IEntityTracker entityTracker, IIdentity identity, IApplicationAuditContextProvider auditContextProvider, ITimeService time)
    {
        _entityTracker = entityTracker;
        _identity = identity;
        _auditContextProvider = auditContextProvider;
        _time = time;
    }

    public IApplicationAuditContext BeforeExecution()
    {
        _auditContextProvider.SetCurrent(new ApplicationAuditContext(_identity.GlobalId.ToString(), _time.SystemDate()));
        return _auditContextProvider.GetCurrent();
    }

    public void OnExecutionComplete(DateTime executionDate)
    {
        var context = _auditContextProvider.GetCurrent();

        foreach (var createdEntity in _entityTracker.GetCreatedEntities())
        {
            if (createdEntity is IAggregateRoot aggregateRoot)
                aggregateRoot.OnCreate(context.By, context.At);

            if (createdEntity is IHasAudit auditableEntity)
                auditableEntity.Audit.Created(context);
        }

        foreach (var modifiedEntity in _entityTracker.GetModifiedEntities())
        {
            if (modifiedEntity is IAggregateRoot aggregateRoot)
                aggregateRoot.OnModify(context.By, context.At);

            if (modifiedEntity is IHasAudit hasAudit)
                hasAudit.Audit.Modified(context);
        }

        foreach (var deletedEntity in _entityTracker.GetDeletedEntities())
        {
            if (deletedEntity is IAggregateRoot aggregateRoot)
                aggregateRoot.OnDelete(context.By, context.At);

            if (deletedEntity is IHasAudit hasAudit)
                hasAudit.Audit.Deleted(context);
        }
    }
}