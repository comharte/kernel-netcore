namespace Comharte.Kernel.Components.Execution.Metadata;

public interface IExecutionMetadata : IReadOnlyDictionary<string, StringValues>
{
    public string Protocol { get; }
    public string RequestType { get; }
    public string RequestId { get; }
    public string CorrelationId { get; }
    public string CausationId { get; }
}
