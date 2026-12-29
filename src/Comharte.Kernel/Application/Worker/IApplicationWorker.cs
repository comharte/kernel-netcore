namespace Comharte.Kernel.Application.Worker;

public interface IApplicationWorker
{
    public Task<EmptyResult> ProcessAsync(string requestType, BinaryData payload, Func<IApplicationContextBuilder, ApplicationContext> buildContext, CancellationToken cancellationToken);

    public Task<TResponse> ProcessAsync<TRequest, TResponse>(TRequest request, Func<IApplicationContextBuilder, ApplicationContext> buildContext, CancellationToken cancellationToken)
        where TRequest : IRequest<TResponse>
        where TResponse : IRequestResult;

    public Task<EmptyResult> ProcessAsync<TRequest>(TRequest request, Func<IApplicationContextBuilder, ApplicationContext> buildContext, CancellationToken cancellationToken) where TRequest : IRequest;
}