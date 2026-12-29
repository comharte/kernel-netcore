namespace Comharte.Kernel.Hosting.Endpoints;

public interface IEndpointRouting
{
    string Method { get; }

    string Path { get; }

    EndpointRoutingModelBindingType BindingType { get; }
}

public record EndpointRouting : IEndpointRouting
{
    public required string Method { get; init; }

    public required string Path { get; init; }

    public required EndpointRoutingModelBindingType BindingType { get; init; }
}

public enum EndpointRoutingModelBindingType
{
    FromBody,
    AsParameters,
    Custom
}
