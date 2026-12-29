namespace Comharte.Kernel.Hosting.Endpoints;

public interface IEndpointGroup : IReadOnlyCollection<IEndpoint>
{
    public void AddEndpoint<THostingRequest>(string method,
        string? overrideAction,
        EndpointRoutingModelBindingType bindingType,
        IEndpointExecution<THostingRequest> execution,
        IEndpointAuthorizationBuilder? authorizationBuilder = null)
        where THostingRequest : notnull;
}

public class EndpointGroup : IEndpointGroup
{
    private readonly HashSet<IEndpoint> _endpoints = [];

    private readonly string _groupName;

    private readonly IEndpointAuthorizationBuilder _groupDefaultAuthorizationBuilder;

    public EndpointGroup(string groupName, IEndpointAuthorizationBuilder? groupDefaultAuthorizationBuilder = null)
    {
        _groupName = groupName;
        _groupDefaultAuthorizationBuilder = groupDefaultAuthorizationBuilder ?? new EndpointAuthorizationRequireAuthenticatedUser();
    }

    public int Count => _endpoints.Count;

    public IEnumerator<IEndpoint> GetEnumerator()
        => _endpoints.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable)_endpoints).GetEnumerator();

    private IEndpointAuthorizationBuilder GetAuthorizationBuilder(IEndpointAuthorizationBuilder? endpointAuthorizationBuilder)
        => endpointAuthorizationBuilder ?? _groupDefaultAuthorizationBuilder;

    public void AddEndpoint<THostingRequest>(string method,
        string? overrideAction,
        EndpointRoutingModelBindingType bindingType,
        IEndpointExecution<THostingRequest> execution,
        IEndpointAuthorizationBuilder? authorizationBuilder = null)
        where THostingRequest : notnull
        => _endpoints.Add(new Endpoint<THostingRequest>(new EndpointRouting()
        {
            Method = method,
            Path = string.IsNullOrEmpty(overrideAction)
                ? HttpRoutings.GetServiceRoute<THostingRequest>(_groupName)
                : HttpRoutings.GetServiceRoute(overrideAction, _groupName),
            BindingType = bindingType
        }, execution, GetAuthorizationBuilder(authorizationBuilder)));
}