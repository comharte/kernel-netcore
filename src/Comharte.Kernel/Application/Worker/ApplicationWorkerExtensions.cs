namespace Comharte.Kernel.Application.Worker;

public static class ApplicationWorkerExtensions
{
    private static Func<IApplicationContextBuilder, ApplicationContext> CreateApplicationContextBuilder(ApplicationWorkerContext context)
        => (configureContext) =>
        {
            return configureContext.Build(new ApplicationContextBuilderRequest()
            {
                SuppressTransaction = context.SuppressTransaction,
                IsExecutionRequired = context.IsExecutionRequired
            },
                configureIdentity =>
                {
                    if (context.UseSystemIdentity)
                    {
                        configureIdentity.AuthenticateSystem();
                    }
                    else
                    {
                        configureIdentity.AuthenticateAnonymous();
                    }
                },
                configureMetadata =>
                {
                    configureMetadata.Initialize(new ExecutionMetadataInitializationRequest()
                    {
                        Protocol = context.Protocol,
                        RequestType = context.RequestType,
                        RequestId = context.RequestId,
                        CorrelationId = context.CorrelationId,
                        CausationId = context.CausationId,
                    });
                });
        };

    public static Task<TResponse> ProcessAsync<TRequest, TResponse>(this IApplicationWorker applicationWorker, TRequest request, ApplicationWorkerContext workerContext, CancellationToken cancellationToken)
    where TRequest : IRequest<TResponse>
    where TResponse : IRequestResult
        => applicationWorker.ProcessAsync<TRequest, TResponse>(request, CreateApplicationContextBuilder(workerContext), cancellationToken);

    public static Task<EmptyResult> ProcessAsync<TRequest>(this IApplicationWorker applicationWorker, TRequest request, ApplicationWorkerContext workerContext, CancellationToken cancellationToken)
        where TRequest : IRequest
        => applicationWorker.ProcessAsync<TRequest>(request, CreateApplicationContextBuilder(workerContext), cancellationToken);

    public static Task<EmptyResult> ProcessAsync(this IApplicationWorker applicationWorker, string requestType, BinaryData payload, ApplicationWorkerContext workerContext, CancellationToken cancellationToken)
        => applicationWorker.ProcessAsync(requestType, payload, CreateApplicationContextBuilder(workerContext), cancellationToken);
}