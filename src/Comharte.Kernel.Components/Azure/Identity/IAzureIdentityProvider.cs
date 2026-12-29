namespace Comharte.Kernel.Components.Azure.Identity;

public interface IAzureIdentityProvider : IReadOnlyDictionary<string, IAzureIdentity>
{
    IAzureIdentity Default { get; }
}
