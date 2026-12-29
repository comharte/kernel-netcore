namespace Comharte.Kernel.Application.Context;

internal class ApplicationContextBuilder : IApplicationContextBuilder
{
    private readonly IIdentityProvider _identityProvider;

    private readonly IExecutionMetadataProvider _metadataProvider;

    private bool _isBuilt;

    public ApplicationContextBuilder(IIdentityProvider identityProvider, IExecutionMetadataProvider metadataProvider)
    {
        _identityProvider = identityProvider;
        _metadataProvider = metadataProvider;
    }

    public ApplicationContext Build(ApplicationContextBuilderRequest builderRequest,
        Action<IIdentityProvider> configureIdentity,
        Action<IExecutionMetadataProvider> configureMetadata)
    {
        if (_isBuilt)
        {
            throw new InternalServiceException("Application context has already been built.");
        }

        configureIdentity(_identityProvider);
        configureMetadata(_metadataProvider);
        _identityProvider.ThrowIfNotConfigured();
        _metadataProvider.ThrowIfNotInitialized();

        var executionMetadata = _metadataProvider.GetCurrent();
        var identity = _identityProvider.GetIdentity();

        LoggerContext.AddProperty("RequestId", executionMetadata.RequestId);
        LoggerContext.AddProperty("CorrelationId", executionMetadata.CorrelationId);
        LoggerContext.AddProperty("CausationId", executionMetadata.CausationId);
        LoggerContext.AddProperty("IdentityGlobalId", identity.GlobalId.ToString());
        LoggerContext.AddProperty("RequestType", executionMetadata.RequestType);
        LoggerContext.AddProperty("Protocol", executionMetadata.Protocol);

        _isBuilt = true;
        return ApplicationContext.Create(builderRequest);
    }
}