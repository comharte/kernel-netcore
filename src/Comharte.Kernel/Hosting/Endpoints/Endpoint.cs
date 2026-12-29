namespace Comharte.Kernel.Hosting.Endpoints;

public interface IEndpoint
{
    public IEndpointRouteBuilder Register(IEndpointRouteBuilder builder, bool internalRoutingEnabled);
}

public class Endpoint<THostingRequest> : IEndpoint
    where THostingRequest : notnull
{
    private readonly IEndpointRouting _routing;

    private readonly IEndpointExecution<THostingRequest> _execution;

    private readonly IEndpointAuthorizationBuilder _authorizationBuilder;

    private readonly Delegate _executionDelegate;

    private readonly Delegate _internalExecutionDelegate;

    public Endpoint(IEndpointRouting routing, IEndpointExecution<THostingRequest> execution, IEndpointAuthorizationBuilder authorizationBuilder)
    {
        _routing = routing;
        _execution = execution;
        _authorizationBuilder = authorizationBuilder;
        _internalExecutionDelegate = ExecuteFromBody;
        _executionDelegate = _routing.BindingType switch
        {
            EndpointRoutingModelBindingType.FromBody => ExecuteFromBody,
            EndpointRoutingModelBindingType.AsParameters => ExecuteAsParameters,
            EndpointRoutingModelBindingType.Custom => ExecuteCustom,
            _ => throw new InternalServiceCriticalException($"Unsupported request binding type: {_routing.BindingType}")
        };
    }

    public IEndpointRouteBuilder Register(IEndpointRouteBuilder builder, bool internalRoutingEnabled)
    {
        var routeHandler = builder.MapMethods(_routing.Path,
            [_routing.Method],
            _executionDelegate);

        if (_routing.BindingType == EndpointRoutingModelBindingType.AsParameters)
            routeHandler.DisableAntiforgery();

        _authorizationBuilder.AddAuthorization(routeHandler);

        if (internalRoutingEnabled)
        {
            _authorizationBuilder.AddAuthorization(builder.MapMethods(HttpRoutings.GetServiceInternalRoute(_routing.Path),
                [HttpMethod.Post.ToString()],
                _internalExecutionDelegate));
        }

        return builder;
    }

    private async Task<IResult> ExecuteAsync(THostingRequest request, IApplication application, IEndpointApplicationContextBuilder contextBuilder, ILogger<Endpoint<THostingRequest>> logger, HttpContext httpContext, CancellationToken cancellationToken)
        => await _execution.ExecuteAsync(application,
            request,
            contextBuilder.Build<THostingRequest>(_execution.SuppressTransaction, httpContext),
            logger,
            cancellationToken);

    private async Task<IResult> ExecuteFromBody([FromBody] THostingRequest request, IApplication application, IEndpointApplicationContextBuilder contextBuilder, ILogger<Endpoint<THostingRequest>> logger, HttpContext httpContext, CancellationToken cancellationToken)
        => await ExecuteAsync(request, application, contextBuilder, logger, httpContext, cancellationToken);

    private async Task<IResult> ExecuteAsParameters([AsParameters] THostingRequest request, IApplication application, IEndpointApplicationContextBuilder contextBuilder, ILogger<Endpoint<THostingRequest>> logger, HttpContext httpContext, CancellationToken cancellationToken)
        => await ExecuteAsync(request, application, contextBuilder, logger, httpContext, cancellationToken);

    private async Task<IResult> ExecuteCustom(THostingRequest request, IApplication application, IEndpointApplicationContextBuilder contextBuilder, ILogger<Endpoint<THostingRequest>> logger, HttpContext httpContext, CancellationToken cancellationToken)
        => await ExecuteAsync(request, application, contextBuilder, logger, httpContext, cancellationToken);
}