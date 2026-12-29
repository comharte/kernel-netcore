namespace Comharte.Kernel.Tests.Unit.Hosting.Endpoints;

public class EndpointGroupExtensionsTests
{
    // ── SuppressTransaction ───────────────────────────────────────────────

    [Fact]
    public void AddCommandEndpoint_SuppressTransaction_IsFalse()
    {
        var group = new CapturingEndpointGroup();

        group.AddCommandEndpoint<TestCommand>();

        Assert.False(group.CapturedExecution<TestCommand>().SuppressTransaction);
    }

    [Fact]
    public void AddQueryEndpoint_SuppressTransaction_IsTrue()
    {
        var group = new CapturingEndpointGroup();

        group.AddQueryEndpoint<TestQuery, TestQueryResult>();

        Assert.True(group.CapturedExecution<TestQuery>().SuppressTransaction);
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    public record TestCommand : ICommand;
    public record TestQuery : IQuery<TestQueryResult>;
    public record TestQueryResult : IQueryResult;

    private sealed class CapturingEndpointGroup : IEndpointGroup
    {
        private readonly Dictionary<Type, object> _executions = [];

        public int Count => _executions.Count;

        public IEndpointExecution<THostingRequest> CapturedExecution<THostingRequest>()
            where THostingRequest : notnull
            => (IEndpointExecution<THostingRequest>)_executions[typeof(THostingRequest)];

        public void AddEndpoint<THostingRequest>(string method, string? overrideAction,
            EndpointRoutingModelBindingType bindingType, IEndpointExecution<THostingRequest> execution,
            IEndpointAuthorizationBuilder? authorizationBuilder = null)
            where THostingRequest : notnull
            => _executions[typeof(THostingRequest)] = execution;

        public IEnumerator<IEndpoint> GetEnumerator() => Enumerable.Empty<IEndpoint>().GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
