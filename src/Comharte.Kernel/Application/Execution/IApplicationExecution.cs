namespace Comharte.Kernel.Application.Execution;

internal interface IApplicationExecution<TResponse>
{
    public bool HandlerFound { get; }

    public Task<TResponse> HandleAsync(CancellationToken cancellationToken);

    public Task AuthorizeAsync(CancellationToken cancellationToken);

    public Task ValidateAsync(CancellationToken cancellationToken);
}