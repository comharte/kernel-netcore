namespace Comharte.Kernel.Application.Execution;

internal interface IApplicationExecutionFactory
{
    public IApplicationExecution<TResponse> Create<TRequest, TResponse>(TRequest request)
        where TRequest : IRequest<TResponse>
        where TResponse : IRequestResult;

    public IApplicationExecution<EmptyResult> Create<TRequest>(TRequest request, bool isExecutionRequired)
        where TRequest : IRequest;

    public IApplicationExecution<EmptyResult> Create(string requestType, BinaryData payload, bool isExecutionRequired);
}

internal class ApplicationExecutionFactory : IApplicationExecutionFactory
{
    private readonly IServiceProvider _serviceProvider;

    private readonly ITimeService _timeService;

    public ApplicationExecutionFactory(IServiceProvider serviceProvider, ITimeService timeService)
    {
        _serviceProvider = serviceProvider;
        _timeService = timeService;
    }

    public IApplicationExecution<TResponse> Create<TRequest, TResponse>(TRequest request)
        where TRequest : IRequest<TResponse>
        where TResponse : IRequestResult
        => _serviceProvider.GetRequiredService<IRequestExecution<TRequest, TResponse>>().SetRequest(request);

    public IApplicationExecution<EmptyResult> Create<TRequest>(TRequest request, bool isExecutionRequired)
        where TRequest : IRequest
        => _serviceProvider.GetKeyedService<IRequestVoidExecution>(typeof(TRequest).FullName)?.SetRequest(request)
            ?? (isExecutionRequired
                ? throw new NotFoundException($"No handler registered for '{typeof(TRequest).FullName}'.")
                : new RequestEmptyExecution(_timeService));

    public IApplicationExecution<EmptyResult> Create(string requestType, BinaryData payload, bool isExecutionRequired)
        => _serviceProvider.GetKeyedService<IRequestVoidExecution>(requestType)?.SetRequest(payload)
            ?? (isExecutionRequired
                ? throw new NotFoundException($"No handler registered for '{requestType}'.")
                : new RequestEmptyExecution(_timeService));
}