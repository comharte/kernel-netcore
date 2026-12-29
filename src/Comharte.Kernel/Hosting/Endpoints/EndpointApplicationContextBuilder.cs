namespace Comharte.Kernel.Hosting.Endpoints;

public interface IEndpointApplicationContextBuilder
{
    public ApplicationContext Build<TRequest>(bool suppressTransaction, HttpContext context);
}

internal class EndpointApplicationContextBuilder : IEndpointApplicationContextBuilder
{
    private readonly IApplicationContextBuilder _contextBuilder;

    private readonly IHttpWellKnownHeaders _httpWellknownHeaders;

    private readonly IHttpWellKnownProtectedHeaders _httpWellKnownProtectedHeaders;

    public EndpointApplicationContextBuilder(IApplicationContextBuilder contextBuilder, IHttpWellKnownHeaders httpWellknownHeaders, IHttpWellKnownProtectedHeaders httpWellKnownProtectedHeaders)
    {
        _contextBuilder = contextBuilder;
        _httpWellknownHeaders = httpWellknownHeaders;
        _httpWellKnownProtectedHeaders = httpWellKnownProtectedHeaders;
    }

    public ApplicationContext Build<TRequest>(bool suppressTransaction, HttpContext context)
        => _contextBuilder.Build(new ApplicationContextBuilderRequest { SuppressTransaction = suppressTransaction, IsExecutionRequired = true },
            identityProvider =>
            {
                if (context.User.Identity?.IsAuthenticated ?? false)
                {
                    identityProvider.Authenticate(context.User);
                }
                else
                {
                    identityProvider.AuthenticateAnonymous();
                }
            },
            metadataProvider =>
            {
                metadataProvider.Initialize(FindMetadata<TRequest>(context.Request.Headers));
            });

    private ExecutionMetadataInitializationRequest FindMetadata<TRequest>(IHeaderDictionary requestHeaders)
        => new()
        {
            Protocol = "http",
            RequestType = typeof(TRequest).Name,
            CorrelationId = _httpWellknownHeaders.TryFindCorrelationId(requestHeaders, out var correlationId) ? correlationId : null,
            RequestId = _httpWellknownHeaders.TryFindRequestId(requestHeaders, out var requestId) ? requestId : null,
            CausationId = _httpWellknownHeaders.TryFindCausationId(requestHeaders, out var causationId) ? causationId : null,
            Metadata = requestHeaders
                .Where(kvp => !_httpWellKnownProtectedHeaders.IsProtected(kvp.Key))
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)
        };
}