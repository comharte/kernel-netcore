namespace Comharte.Kernel.Components.Azure.Identity;

internal record AzureIdentityOptions
{
    public AzureIdentity? DefaultIdentity { get; init; }
}
