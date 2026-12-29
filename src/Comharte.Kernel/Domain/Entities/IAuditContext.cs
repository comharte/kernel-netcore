namespace Comharte.Kernel.Domain.Entities;

public interface IAuditContext
{
    public string By { get; }

    public DateTime At { get; }
}