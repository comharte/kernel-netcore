namespace Comharte.Kernel.Domain.Entities;

public class Audit
{
    public static Audit Empty => new();

    public static Audit Create(string createdBy, DateTime createdAt)
        => new Audit().Created(createdBy, createdAt);

    private Audit() { }

    public bool IsDeleted { get; private set; } = false;
    public string CreatedBy { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; } = DateTime.MinValue;
    public string ModifiedBy { get; private set; } = string.Empty;
    public DateTime ModifiedAt { get; private set; } = DateTime.MinValue;

    public Audit Created(string createdBy, DateTime createdAt)
    {
        CreatedBy = createdBy;
        CreatedAt = createdAt;
        ModifiedBy = createdBy;
        ModifiedAt = createdAt;
        return this;
    }

    public void Modified(string modifiedBy, DateTime modifiedAt)
    {
        ModifiedBy = modifiedBy;
        ModifiedAt = modifiedAt;
    }

    public void Deleted(string modifiedBy, DateTime modifiedAt)
    {
        IsDeleted = true;
        ModifiedBy = modifiedBy;
        ModifiedAt = modifiedAt;
    }
}
