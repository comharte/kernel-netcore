namespace Comharte.Kernel.Application.Execution;

internal interface IRequestExecution<TRequest, TResponse> : IApplicationExecution<TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : IRequestResult
{
    public IApplicationExecution<TResponse> SetRequest(TRequest request);
}

internal class RequestExecution<TRequest, TResponse> : RequestBaseExecution<TRequest, TResponse>, IRequestExecution<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : IRequestResult
{
    private readonly IRequestHandler<TRequest, TResponse> _requestHandler;

    public RequestExecution(IRequestHandler<TRequest, TResponse> requestHandler,
        IEnumerable<IRequestAuthorization<TRequest>> requestAuthorizations,
        IEnumerable<IRequestValidator<TRequest>> requestValidations)
        : base(requestAuthorizations, requestValidations)
    {
        _requestHandler = requestHandler;
    }

    public override async Task<TResponse> HandleInternalAsync(CancellationToken cancellationToken)
        => await _requestHandler.HandleAsync(Request, cancellationToken);
}