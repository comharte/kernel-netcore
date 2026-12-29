namespace Comharte.Kernel.Application.Execution;

internal abstract class RequestBaseExecution<TRequest, TResponse> : IApplicationExecution<TResponse>
    where TRequest : IRequest
{
    private readonly IReadOnlyList<IRequestAuthorization<TRequest>> _requestAuthorizations;

    private readonly IReadOnlyList<IRequestValidator<TRequest>> _requestValidations;

    private TRequest? _request;

    public RequestBaseExecution(IEnumerable<IRequestAuthorization<TRequest>> requestAuthorizations, IEnumerable<IRequestValidator<TRequest>> requestValidations)
    {
        _requestAuthorizations = [.. requestAuthorizations];
        _requestValidations = [.. requestValidations];
    }

    public bool HandlerFound => true;

    public TRequest Request => _request ?? throw new InternalServiceException("Request has not been set.");

    public IApplicationExecution<TResponse> SetRequest(TRequest request)
    {
        if (_request != null)
        {
            throw new InternalServiceException("Request has already been set.");
        }

        _request = request;
        return this;
    }

    public async Task AuthorizeAsync(CancellationToken cancellationToken)
    {
        if (!_requestAuthorizations.Any())
        {
            return;
        }

        var failures = await Task.WhenAll(_requestAuthorizations.Select(x => x.AuthorizeAsync(Request, cancellationToken)))
            .ContinueWith(t => t.Result.Where(x => x.IsFailure).SelectMany(x => x));

        if (failures.Any())
        {
            throw new PolicyAccessDeniedException(failures);
        }
    }

    public async Task ValidateAsync(CancellationToken cancellationToken)
    {
        if (!_requestValidations.Any())
        {
            return;
        }

        var failures = await Task.WhenAll(_requestValidations.Select(x => x.ValidateAsync(Request, cancellationToken)))
            .ContinueWith(t => t.Result.Where(x => x.IsFailure).SelectMany(x => x));

        if (failures.Any())
        {
            throw new InvalidRequestException(failures);
        }
    }

    public abstract Task<TResponse> HandleInternalAsync(CancellationToken cancellationToken);

    public async Task<TResponse> HandleAsync(CancellationToken cancellationToken)
    {
        return await HandleInternalAsync(cancellationToken);
    }
}