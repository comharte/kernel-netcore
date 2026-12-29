namespace Comharte.Kernel.Hosting.Endpoints;

public interface IEndpointExecution<THostingRequest>
    where THostingRequest : notnull
{
    public bool SuppressTransaction { get; }

    public Task<IResult> ExecuteAsync(IApplication application, THostingRequest request, ApplicationContext context, ILogger logger, CancellationToken cancellationToken);
}

public class EndpointExecution<THostingRequest, THostingResponse, TApplicationRequest, TApplicationResponse> : IEndpointExecution<THostingRequest>
    where THostingRequest : notnull
{
    private record FailureResponse
    {
        public required string Code { get; init; }

        public required string Message { get; init; }

        public Dictionary<string, StringValues> Parameters { get; init; } = [];
    }

    private readonly Func<THostingRequest, TApplicationRequest> _requestMapping;

    private readonly Func<TApplicationResponse, THostingResponse> _responseMapping;

    private readonly IEndpointExecutionProcessor<TApplicationRequest, TApplicationResponse> _processor;

    public EndpointExecution(IEndpointExecutionProcessor<TApplicationRequest, TApplicationResponse> processor,
        Func<THostingRequest, TApplicationRequest> requestMapping,
        Func<TApplicationResponse, THostingResponse> responseMapping)
    {
        _requestMapping = requestMapping;
        _responseMapping = responseMapping;
        _processor = processor;
    }

    public bool SuppressTransaction { get; init; } = false;

    public async Task<IResult> ExecuteAsync(IApplication application, THostingRequest request, ApplicationContext context, ILogger logger, CancellationToken cancellationToken)
    {
        try
        {
            var applicationResponse = await _processor.ProcessAsync(application, _requestMapping(request), context, cancellationToken);

            return CreateSuccessResult(_responseMapping(applicationResponse));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while executing the endpoint.");
            return CreateErrorResult(ex);
        }
    }

    private static IResult CreateSuccessResult(THostingResponse hostingResponse)
        => Results.Ok(hostingResponse);

    private static IResult CreateErrorResult(Exception exception)
    {
        var (statusCode, failure) = exception switch
        {
            InvalidRequestException ex => (StatusCodes.Status400BadRequest, BuildFailure(ex)),
            DomainException ex => (StatusCodes.Status400BadRequest, BuildFailure(ex)),
            AccessDeniedException ex => (StatusCodes.Status403Forbidden, BuildFailure(ex)),
            NotFoundException ex => (StatusCodes.Status404NotFound, BuildFailure(ex)),
            ServiceException ex => (StatusCodes.Status500InternalServerError, BuildFailure(ex)),
            _ => (StatusCodes.Status500InternalServerError, BuildFailure(exception))
        };

        return Results.Json(failure, statusCode: statusCode);
    }

    private static FailureResponse BuildFailure(DomainException exception)
        => new()
        {
            Code = exception.Code,
            Message = exception.Message
        };

    private static FailureResponse BuildFailure(ServiceException exception)
        => new()
        {
            Code = exception.Message,
            Message = exception.Message,
            Parameters = exception.MessageParameters
                .ToDictionary(kvp => kvp.Key, kvp => new StringValues(kvp.Value))
        };

    private static FailureResponse BuildFailure(Exception exception)
        => new()
        {
            Code = exception.GetType().Name,
            Message = exception.Message
        };
}

public class EndpointExecution<TApplicationRequest, TApplicationResponse>
    : EndpointExecution<TApplicationRequest, TApplicationResponse, TApplicationRequest, TApplicationResponse>
    where TApplicationRequest : notnull
{
    public EndpointExecution(IEndpointExecutionProcessor<TApplicationRequest, TApplicationResponse> processor)
        : base(processor, (request) => request, (response) => response)
    {
    }
}