namespace Comharte.Kernel.Application.Orchestrators;

internal interface IApplicationOrchestrators
{
    ITransactionOrchestrator Transaction { get; }

    IAuditOrchestrator Audit { get; }

    IEventsOrchestrator Messaging { get; }

    IIdempotencyOrchestrator Idempotency { get; }
}

internal class ApplicationOrchestrators : IApplicationOrchestrators
{
    private readonly ITransactionOrchestrator _transaction;

    private readonly IAuditOrchestrator _audit;

    private readonly IEventsOrchestrator _messaging;

    private readonly IIdempotencyOrchestrator _idempotency;

    public ApplicationOrchestrators(ITransactionOrchestrator transaction,
        IAuditOrchestrator audit,
        IEventsOrchestrator messaging,
        IIdempotencyOrchestrator idempotency)
    {
        _transaction = transaction;
        _audit = audit;
        _messaging = messaging;
        _idempotency = idempotency;
    }

    public ITransactionOrchestrator Transaction => _transaction;

    public IAuditOrchestrator Audit => _audit;

    public IEventsOrchestrator Messaging => _messaging;

    public IIdempotencyOrchestrator Idempotency => _idempotency;
}
