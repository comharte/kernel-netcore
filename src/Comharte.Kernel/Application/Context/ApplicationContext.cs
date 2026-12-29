namespace Comharte.Kernel.Application.Context;

public sealed class ApplicationContext
{
    internal static ApplicationContext Create(ApplicationContextBuilderRequest builderRequest)
        => new(builderRequest.SuppressTransaction, builderRequest.IsExecutionRequired);

    private readonly bool _suppressTransaction;

    private readonly bool _isExecutionRequired;

    private ApplicationContext(bool suppressTransaction, bool isExecutionRequired)
    {
        _suppressTransaction = suppressTransaction;
        _isExecutionRequired = isExecutionRequired;
    }

    public bool SuppressTransaction => _suppressTransaction;

    public bool IsExecutionRequired => _isExecutionRequired;    
}