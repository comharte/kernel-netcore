namespace Comharte.Kernel.Components.Execution.Metadata;

public interface IExecutionMetadataProvider
{
    public IExecutionMetadata Initialize(ExecutionMetadataInitializationRequest request);

    public IExecutionMetadata GetCurrent();

    public void ThrowIfNotInitialized();
}
