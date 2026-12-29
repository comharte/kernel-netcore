namespace Comharte.Kernel.Application;

internal class Application : IApplication
{
    private readonly IApplicationExecutionFactory _executionFactory;

    private readonly IApplicationOrchestrators _orchestrators;

    private readonly ILogger<Application> _logger;

    public Application(IApplicationExecutionFactory executionFactory,
        IApplicationOrchestrators orchestrators,
        ILogger<Application> logger)
    {
        _executionFactory = executionFactory;
        _orchestrators = orchestrators;
        _logger = logger;
    }

    public async Task<TResponse> ProcessAsync<TRequest, TResponse>(TRequest request, ApplicationContext context, CancellationToken cancellationToken)
        where TRequest : IRequest<TResponse>
        where TResponse : IRequestResult
        => await ProcessAsync(() => _executionFactory.Create<TRequest, TResponse>(request), context, cancellationToken);

    public async Task<EmptyResult> ProcessAsync<TRequest>(TRequest request, ApplicationContext context, CancellationToken cancellationToken)
        where TRequest : IRequest
        => await ProcessAsync(() => _executionFactory.Create(request, context.IsExecutionRequired), context, cancellationToken);

    public async Task<EmptyResult> ProcessAsync(string requestType, BinaryData payload, ApplicationContext context, CancellationToken cancellationToken)
        => await ProcessAsync(() => _executionFactory.Create(requestType, payload, context.IsExecutionRequired), context, cancellationToken);

    private bool TryCreateExecutionWithHandler<TResponse>(Func<IApplicationExecution<TResponse>> executionFactory, out IApplicationExecution<TResponse> execution)
    {
        execution = executionFactory();

        if (!execution.HandlerFound)
        {
            _logger.LogWarning("No handler registered for the request. Skipping execution.");
            return false;
        }

        return true;
    }

    private async Task<TResponse> ProcessAsync<TResponse>(Func<IApplicationExecution<TResponse>> executionFactory, ApplicationContext context, CancellationToken cancellationToken)
    {
        try
        {
            var audit = _orchestrators.Audit.BeforeExecution();

            if (!TryCreateExecutionWithHandler(executionFactory, out var execution))
            {
                return await execution.HandleAsync(cancellationToken);
            }

            await execution.AuthorizeAsync(cancellationToken);

            var idempotencyResult = await _orchestrators.Idempotency.GetPreviousExecutionResultAsync<TResponse>(cancellationToken);

            if (idempotencyResult != null)
            {
                return idempotencyResult;
            }

            await execution.ValidateAsync(cancellationToken);

            await _orchestrators.Transaction.InitializeTransactionAsync(context.SuppressTransaction, cancellationToken);

            var result = await execution.HandleAsync(cancellationToken);

            _orchestrators.Audit.OnExecutionComplete(audit.At);

            await _orchestrators.Messaging.SaveEventsAsync(cancellationToken);

            await _orchestrators.Transaction.CompleteTransactionAsync(cancellationToken);

            await _orchestrators.Idempotency.SetExecutionResultAsync(result, cancellationToken);

            await _orchestrators.Messaging.PublishEventsAsync(cancellationToken);

            return result;
        }
        catch (TransactionException ex)
        {
            _logger.LogError(ex, "A transaction error occurred while processing the request.");
            throw;
        }
        catch (ServiceException ex)
        {
            _logger.LogError(ex, "A service error occurred while processing the request.");
            await _orchestrators.Transaction.CompleteTransactionAsync(ex, cancellationToken);
            throw;
        }
        catch (DomainException ex)
        {
            _logger.LogError(ex, "A domain error occurred while processing the request.");
            await _orchestrators.Transaction.CompleteTransactionAsync(ex, cancellationToken);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while processing the request.");
            await _orchestrators.Transaction.CompleteTransactionAsync(ex, cancellationToken);
            throw new InternalServiceException("An unexpected error occurred while processing the request.");
        }
    }
}