namespace Comharte.Kernel.Domain.Entities;

public interface IHasAudit
{
    Audit Audit { get; }
}
