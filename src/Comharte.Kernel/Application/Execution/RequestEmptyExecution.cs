namespace Comharte.Kernel.Application.Execution;

internal class RequestEmptyExecution : IApplicationExecution<EmptyResult>
{
    private readonly ITimeService _timeService;

    public RequestEmptyExecution(ITimeService timeService)
    {
        _timeService = timeService;
    }

    public bool HandlerFound => false;

    public DateTime ExecutionDate => _timeService.SystemDate();

    public Task AuthorizeAsync(CancellationToken cancellationToken)
        => Task.CompletedTask;

    public Task<EmptyResult> HandleAsync(CancellationToken cancellationToken)
        => EmptyResult.Success;

    public Task ValidateAsync(CancellationToken cancellationToken)
        => Task.CompletedTask;
}