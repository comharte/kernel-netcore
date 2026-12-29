namespace Comharte.Kernel.Domain.Entities;

public static class AuditContextExtensions
{
    public static Audit Created(this IAuditContext context)
        => Audit.Create(context.By, context.At);

    public static void Created(this Audit audit, IAuditContext context)
        => audit.Created(context.By, context.At);

    public static void Modified(this Audit audit, IAuditContext context)
        => audit.Modified(context.By, context.At);

    public static void Deleted(this Audit audit, IAuditContext context)
        => audit.Deleted(context.By, context.At);
}
