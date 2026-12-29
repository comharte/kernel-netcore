namespace Comharte.Kernel.Application.Execution;

internal interface IRequestVoidExecution : IApplicationExecution<EmptyResult>
{
    public IApplicationExecution<EmptyResult> SetRequest(object request);
}

internal class RequestVoidExecution<TRequest> : RequestBaseExecution<TRequest, EmptyResult>, IRequestVoidExecution
    where TRequest : IRequest
{
    private static readonly JsonSerializerOptions _serializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private readonly IRequestHandler<TRequest> _requestHandler;

    public RequestVoidExecution(IRequestHandler<TRequest> requestHandler, IEnumerable<IRequestAuthorization<TRequest>> requestAuthorizations, IEnumerable<IRequestValidator<TRequest>> requestValidations)
        : base(requestAuthorizations, requestValidations)
    {
        _requestHandler = requestHandler;
    }

    public override async Task<EmptyResult> HandleInternalAsync(CancellationToken cancellationToken)
    {
        await _requestHandler.HandleAsync(Request, cancellationToken);
        return EmptyResult.Success;
    }

    public IApplicationExecution<EmptyResult> SetRequest(object request)
    {
        if (request is TRequest typedRequest)
            return base.SetRequest(typedRequest);

        if (request is BinaryData requestData)
            return base.SetRequest(requestData.ToObjectFromJson<TRequest>(_serializerOptions)
                ?? throw new InvalidRequestException($"Failed to deserialize request of type {typeof(TRequest).FullName} from binary data."));

        throw new InvalidRequestException($"Unsupported request type: {request.GetType().FullName}");
    }
}