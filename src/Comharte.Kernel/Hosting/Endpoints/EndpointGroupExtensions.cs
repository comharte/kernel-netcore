namespace Comharte.Kernel.Hosting.Endpoints;

public static class EndpointGroupExtensions
{
    public static void AddEndpoint<THostingRequest>(this IEndpointGroup endpoints,
        string method,
        EndpointRoutingModelBindingType bindingType,
        IEndpointExecution<THostingRequest> execution,
        IEndpointAuthorizationBuilder? authorizationBuilder = null)
        where THostingRequest : notnull
        => endpoints.AddEndpoint<THostingRequest>(method, null, bindingType, execution, authorizationBuilder);

    public static void AddCommandEndpoint<THostingRequest>(this IEndpointGroup endpoints,
        string? overrideAction,
        IEndpointAuthorizationBuilder? authorizationBuilder = null)
        where THostingRequest : ICommand
        => endpoints.AddEndpoint<THostingRequest>(
                HttpMethods.Post.ToString(),
                overrideAction,
                EndpointRoutingModelBindingType.FromBody,
                new EndpointExecution<THostingRequest, EmptyResult>(new EndpointExecutionProcessor<THostingRequest>())
                {
                    SuppressTransaction = false
                },
                authorizationBuilder);

    public static void AddCommandEndpoint<TCommand>(this IEndpointGroup endpoints,
        IEndpointAuthorizationBuilder? authorizationBuilder = null)
        where TCommand : ICommand
        => endpoints.AddCommandEndpoint<TCommand>(null, authorizationBuilder);

    public static void AddQueryEndpoint<TQuery, TQueryResult>(this IEndpointGroup endpoints,
        string? overrideAction,
        IEndpointAuthorizationBuilder? authorizationBuilder = null)
        where TQuery : IQuery<TQueryResult>
        where TQueryResult : IQueryResult
        => endpoints.AddEndpoint<TQuery>(
                HttpMethods.Get.ToString(),
                overrideAction,
                EndpointRoutingModelBindingType.AsParameters,
                new EndpointExecution<TQuery, TQueryResult>(new EndpointExecutionProcessor<TQuery, TQueryResult>())
                {
                    SuppressTransaction = true
                },
                authorizationBuilder);

    public static void AddQueryEndpoint<TQuery, TQueryResult>(this IEndpointGroup endpoints,
        IEndpointAuthorizationBuilder? authorizationBuilder = null)
        where TQuery : IQuery<TQueryResult>
        where TQueryResult : IQueryResult
        => endpoints.AddQueryEndpoint<TQuery, TQueryResult>(null, authorizationBuilder);
}