namespace Comharte.Kernel.Components.Identity;

public interface IIdentity : IReadOnlyDictionary<string, StringValues>
{
    public bool IsAuthenticated { get; }

    public IdentityType IdentityType { get; }

    public Guid GlobalId { get; }
}
