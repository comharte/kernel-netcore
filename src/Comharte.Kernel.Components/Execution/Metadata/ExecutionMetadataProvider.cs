namespace Comharte.Kernel.Components.Execution.Metadata;

internal class ExecutionMetadataProvider : IExecutionMetadataProvider
{
    private readonly object _initializationLock = new();

    private ExecutionMetadata? _currentExecutionMetadata;

    private IExecutionMetadata Initialize(ExecutionMetadataInitializationRequest request, bool throwIfAlreadyInitialized)
    {
        lock (_initializationLock)
        {
            if (_currentExecutionMetadata is not null && throwIfAlreadyInitialized)
            {
                throw new InternalServiceException("Execution metadata has already been initialized.");
            }

            return _currentExecutionMetadata ??= new ExecutionMetadata(request);
        }
    }

    public IExecutionMetadata GetCurrent()
        => _currentExecutionMetadata ?? Initialize(new ExecutionMetadataInitializationRequest(), false);

    public IExecutionMetadata Initialize(ExecutionMetadataInitializationRequest request)
        => Initialize(request, true);

    public void ThrowIfNotInitialized()
        => _ = _currentExecutionMetadata is null
            ? throw new InternalServiceException("Execution metadata has not been initialized.")
            : true;
}