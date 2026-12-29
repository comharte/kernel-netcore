namespace Comharte.Kernel.Hosting.Endpoints;

public class EndpointsOptions : LockedOptions
{
    public EndpointsOptions(Action<EndpointsOptions>? configure)
    {
        configure?.Invoke(this);
        Lock();
    }

    public bool InternalRoutingEnabled { get; private set; } = true;

    public void DisableInternalRouting()
        => ThrowIfLocked(() => InternalRoutingEnabled = false);
}