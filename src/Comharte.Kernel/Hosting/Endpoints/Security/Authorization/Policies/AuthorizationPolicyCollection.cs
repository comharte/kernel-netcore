namespace Comharte.Kernel.Hosting.Endpoints.Security.Authorization.Policies;

public class AuthorizationPolicyCollection
{
    private sealed class AuthorizationPolicyDefinitionWithBuilder(string policyName, Action<AuthorizationPolicyBuilder> builder) : IAuthorizationPolicyDefinitionWithBuilder
    {
        public string PolicyName => policyName;
        public void Build(AuthorizationPolicyBuilder b) => builder(b);
    }

    private sealed class AuthorizationPolicyDefinitionWithContext(string policyName, Func<AuthorizationHandlerContext, bool> authorization) : IAuthorizationPolicyDefinitionWithContext
    {
        public string PolicyName => policyName;
        public bool Authorize(AuthorizationHandlerContext context) => authorization(context);
    }

    private readonly HashSet<IAuthorizationPolicyDefinitionWithBuilder> _policiesWithBuilder = [];

    private readonly HashSet<IAuthorizationPolicyDefinitionWithContext> _policiesWithContext = [];

    internal IReadOnlyCollection<IAuthorizationPolicyDefinitionWithBuilder> PoliciesWithBuilder => _policiesWithBuilder;

    internal IReadOnlyCollection<IAuthorizationPolicyDefinitionWithContext> PoliciesWithContext => _policiesWithContext;

    public void AddPolicy(IAuthorizationPolicyDefinitionWithBuilder policy)
        => _policiesWithBuilder.Add(policy);

    public void AddPolicy(IAuthorizationPolicyDefinitionWithContext policy)
        => _policiesWithContext.Add(policy);

    public void AddPolicy(string policyName, Action<AuthorizationPolicyBuilder> builder)
        => AddPolicy(new AuthorizationPolicyDefinitionWithBuilder(policyName, builder));

    public void AddPolicy(string policyName, Func<AuthorizationHandlerContext, bool> authorization)
        => AddPolicy(new AuthorizationPolicyDefinitionWithContext(policyName, authorization));
}
