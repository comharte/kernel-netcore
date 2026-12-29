namespace Comharte.Kernel.Application;

public interface IApplication
{
    public Task<TResponse> ProcessAsync<TRequest, TResponse>(TRequest request, ApplicationContext context,CancellationToken cancellationToken)
        where TRequest : IRequest<TResponse>
        where TResponse : IRequestResult;

    public Task<EmptyResult> ProcessAsync<TRequest>(TRequest request, ApplicationContext context, CancellationToken cancellationToken)
        where TRequest : IRequest;

    public Task<EmptyResult> ProcessAsync(string requestType, BinaryData payload, ApplicationContext context, CancellationToken cancellationToken);
}


public class EmptyResult
{
    public static implicit operator Task<EmptyResult>(EmptyResult _) => SuccessTask;

    public static readonly Task<EmptyResult> SuccessTask = Task.FromResult(new EmptyResult());

    public static readonly EmptyResult Success = new();
}