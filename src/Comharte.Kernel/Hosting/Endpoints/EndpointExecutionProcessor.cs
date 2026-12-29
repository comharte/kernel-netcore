namespace Comharte.Kernel.Hosting.Endpoints;

public interface IEndpointExecutionProcessor<TApplicationRequest, TApplicationResponse>
{
    Task<TApplicationResponse> ProcessAsync(IApplication application, TApplicationRequest request, ApplicationContext context, CancellationToken cancellationToken);
}

public class EndpointExecutionProcessor<TApplicationRequest> : IEndpointExecutionProcessor<TApplicationRequest, EmptyResult>
    where TApplicationRequest : IRequest
{
    public async Task<EmptyResult> ProcessAsync(IApplication application, TApplicationRequest request, ApplicationContext context, CancellationToken cancellationToken)
        => await application.ProcessAsync(request, context, cancellationToken);
}

public class EndpointExecutionProcessor<TApplicationRequest, TApplicationResponse> : IEndpointExecutionProcessor<TApplicationRequest, TApplicationResponse>
    where TApplicationRequest : IRequest<TApplicationResponse>
    where TApplicationResponse : IRequestResult
{
    public async Task<TApplicationResponse> ProcessAsync(IApplication application, TApplicationRequest request, ApplicationContext context, CancellationToken cancellationToken)
        => await application.ProcessAsync<TApplicationRequest, TApplicationResponse>(request, context, cancellationToken);
}