namespace Comharte.Kernel.Components.Execution.Metadata;

public record ExecutionMetadataInitializationRequest
{
    public string? Protocol { get; init; }
    public string? RequestType { get; init; }
    public string? CorrelationId { get; init; }
    public string? RequestId { get; init; }
    public string? CausationId { get; init; }
    public Dictionary<string, StringValues> Metadata { get; init; } = [];
}
