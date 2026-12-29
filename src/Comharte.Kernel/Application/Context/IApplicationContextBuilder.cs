namespace Comharte.Kernel.Application.Context;

public interface IApplicationContextBuilder
{
    public ApplicationContext Build(ApplicationContextBuilderRequest builderRequest, Action<IIdentityProvider> configureIdentity, Action<IExecutionMetadataProvider> configureMetadata);
}

public record ApplicationContextBuilderRequest
{
    public required bool SuppressTransaction { get; init; }
    public required bool IsExecutionRequired { get; init; }
}