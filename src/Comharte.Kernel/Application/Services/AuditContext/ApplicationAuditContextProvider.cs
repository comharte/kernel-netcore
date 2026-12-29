namespace Comharte.Kernel.Application.Services.AuditContext;

internal interface IApplicationAuditContextProvider
{
    public void SetCurrent(IApplicationAuditContext context);

    public IApplicationAuditContext GetCurrent();
}

internal class ApplicationAuditContextProvider : IApplicationAuditContextProvider
{
    private IApplicationAuditContext? _current;

    public IApplicationAuditContext GetCurrent()
        => _current ?? throw new InternalServiceException("No current application audit context is set.");

    public void SetCurrent(IApplicationAuditContext context)
    {
        if (_current is not null)
        {
            throw new InternalServiceException("Current application audit context is already set.");
        }

        _current = context;
    }
}