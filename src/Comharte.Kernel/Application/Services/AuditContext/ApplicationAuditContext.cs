namespace Comharte.Kernel.Application.Services.AuditContext;

public interface IApplicationAuditContext : IAuditContext;

public record ApplicationAuditContext(string By, DateTime At) : IApplicationAuditContext;