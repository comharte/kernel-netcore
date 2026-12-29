namespace Comharte.Kernel.Components.Shared.Environments;

internal class ServiceInstance : IServiceInstance
{
    private readonly string _id;

    private readonly string _name;

    public ServiceInstance(Guid instanceId, string name)
    {
        var id = $"{name}-{instanceId:N}";
        _id = id.Length > 50 ? id[..50] : id;
        _name = name;
    }

    public string Id => _id;

    public string Name => _name;
}