namespace Comharte.Kernel.Application.Handlers;

public interface IRequestHandler<in TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : IRequestResult
{
    public Task<TResponse> HandleAsync(TRequest request, CancellationToken cancellationToken);
}

public interface IRequestHandler<in TRequest>
    where TRequest : IRequest
{
    public Task HandleAsync(TRequest request, CancellationToken cancellationToken);
}

public interface IRequestAuthorization<in TRequest>
    where TRequest : IRequest
{
    public Task<IExecutionResultWithFailures<string>> AuthorizeAsync(TRequest request, CancellationToken cancellationToken);
}

public interface IRequestValidator<in TRequest>
    where TRequest : IRequest
{
    public Task<IExecutionResultWithFailures<string>> ValidateAsync(TRequest request, CancellationToken cancellationToken);
}