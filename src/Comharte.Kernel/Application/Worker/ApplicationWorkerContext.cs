namespace Comharte.Kernel.Application.Worker;

public record ApplicationWorkerContext
{
    public required string Protocol { get; init; }

    public bool SuppressTransaction { get; init; }

    public bool IsExecutionRequired { get; init; }

    public bool UseSystemIdentity { get; init; }

    public string? RequestType { get; init; }

    public string? RequestId { get; init; } = Guid.NewGuid().ToString();

    public string? CorrelationId { get; init; } = Guid.NewGuid().ToString();

    public string? CausationId { get; init; }
}