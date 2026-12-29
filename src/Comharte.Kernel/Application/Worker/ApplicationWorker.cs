namespace Comharte.Kernel.Application.Worker;

internal class ApplicationWorker : IApplicationWorker
{
    private readonly IServiceScopeFactory _scopeFactory;

    public ApplicationWorker(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    private async Task<TResponse> ProcessAsync<TResponse>(Func<IApplication, ApplicationContext, Task<TResponse>> applicationAction, Func<IApplicationContextBuilder, ApplicationContext> buildContext)
    {
        using var scope = _scopeFactory.CreateScope();
        var contextBuilder = scope.ServiceProvider.GetRequiredService<IApplicationContextBuilder>();
        var context = buildContext(contextBuilder);
        var application = scope.ServiceProvider.GetRequiredService<IApplication>();
        return await applicationAction(application, context);
    }

    public async Task<TResponse> ProcessAsync<TRequest, TResponse>(TRequest request, Func<IApplicationContextBuilder, ApplicationContext> buildContext, CancellationToken cancellationToken)
    where TRequest : IRequest<TResponse>
    where TResponse : IRequestResult
        => await ProcessAsync((application, context) => application.ProcessAsync<TRequest, TResponse>(request, context, cancellationToken), buildContext);

    public async Task<EmptyResult> ProcessAsync<TRequest>(TRequest request, Func<IApplicationContextBuilder, ApplicationContext> buildContext, CancellationToken cancellationToken)
        where TRequest : IRequest
        => await ProcessAsync((application, context) => application.ProcessAsync<TRequest>(request, context, cancellationToken), buildContext);

    public async Task<EmptyResult> ProcessAsync(string requestType, BinaryData payload, Func<IApplicationContextBuilder, ApplicationContext> buildContext, CancellationToken cancellationToken)
        => await ProcessAsync((application, context) => application.ProcessAsync(requestType, payload, context, cancellationToken), buildContext);

}