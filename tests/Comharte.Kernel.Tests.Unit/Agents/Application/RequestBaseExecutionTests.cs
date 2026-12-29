using Comharte.Kernel.Components.Time;

namespace Comharte.Kernel.Tests.Unit.Application;

public class RequestBaseExecutionTests
{
    // ── Authorization ─────────────────────────────────────────────────────

    [Fact]
    public async Task AuthorizeAsync_NoAuthorizations_Succeeds()
    {
        var execution = MakeExecution(authorizations: []);

        await execution.SetRequest(new TestQuery()).AuthorizeAsync(CancellationToken.None); // no throw
    }

    [Fact]
    public async Task AuthorizeAsync_AllPass_Succeeds()
    {
        var execution = MakeExecution(authorizations: [new PassAuthorization(), new PassAuthorization()]);

        await execution.SetRequest(new TestQuery()).AuthorizeAsync(CancellationToken.None); // no throw
    }

    [Fact]
    public async Task AuthorizeAsync_OneFails_ThrowsPolicyAccessDeniedException()
    {
        var execution = MakeExecution(authorizations: [new PassAuthorization(), new FailAuthorization("POLICY_A")]);

        await Assert.ThrowsAsync<PolicyAccessDeniedException>(() =>
            execution.SetRequest(new TestQuery()).AuthorizeAsync(CancellationToken.None));
    }

    [Fact]
    public async Task AuthorizeAsync_MultipleFail_ThrowsWithAllReasons()
    {
        var execution = MakeExecution(authorizations: [new FailAuthorization("POLICY_A"), new FailAuthorization("POLICY_B")]);

        var ex = await Assert.ThrowsAsync<PolicyAccessDeniedException>(() =>
            execution.SetRequest(new TestQuery()).AuthorizeAsync(CancellationToken.None));

        Assert.Contains(ex.Reasons, r => r.Contains("POLICY_A"));
        Assert.Contains(ex.Reasons, r => r.Contains("POLICY_B"));
    }

    // ── Validation ────────────────────────────────────────────────────────

    [Fact]
    public async Task ValidateAsync_NoValidations_Succeeds()
    {
        var execution = MakeExecution(validators: []);

        await execution.SetRequest(new TestQuery()).ValidateAsync(CancellationToken.None); // no throw
    }

    [Fact]
    public async Task ValidateAsync_AllPass_Succeeds()
    {
        var execution = MakeExecution(validators: [new PassValidator(), new PassValidator()]);

        await execution.SetRequest(new TestQuery()).ValidateAsync(CancellationToken.None); // no throw
    }

    [Fact]
    public async Task ValidateAsync_OneFails_ThrowsInvalidRequestException()
    {
        var execution = MakeExecution(validators: [new FailValidator("must not be empty")]);

        await Assert.ThrowsAsync<InvalidRequestException>(() =>
            execution.SetRequest(new TestQuery()).ValidateAsync(CancellationToken.None));
    }

    [Fact]
    public async Task ValidateAsync_MultipleFail_ThrowsWithAllReasons()
    {
        var execution = MakeExecution(validators: [new FailValidator("err1"), new FailValidator("err2")]);

        var ex = await Assert.ThrowsAsync<InvalidRequestException>(() =>
            execution.SetRequest(new TestQuery()).ValidateAsync(CancellationToken.None));

        Assert.Contains(ex.Reasons, r => r == "err1");
        Assert.Contains(ex.Reasons, r => r == "err2");
    }

    // ── SetRequest ────────────────────────────────────────────────────────

    [Fact]
    public void SetRequest_CalledTwice_ThrowsInternalServiceException()
    {
        var execution = MakeExecution();
        execution.SetRequest(new TestQuery());

        Assert.Throws<InternalServiceException>(() => execution.SetRequest(new TestQuery()));
    }

    [Fact]
    public void Request_BeforeSet_ThrowsInternalServiceException()
    {
        var execution = MakeExecution();

        Assert.Throws<InternalServiceException>(() => _ = execution.Request);
    }

    // ── ExecutionDate ─────────────────────────────────────────────────────

    // ── Fixtures ──────────────────────────────────────────────────────────

    public record TestQuery : IQuery<TestQueryResult>;
    public record TestQueryResult : IQueryResult;

    private static TestableExecution MakeExecution(
        IEnumerable<IRequestAuthorization<TestQuery>>? authorizations = null,
        IEnumerable<IRequestValidator<TestQuery>>? validators = null)
        => new(authorizations ?? [], validators ?? []);

    private sealed class TestableExecution(
        IEnumerable<IRequestAuthorization<TestQuery>> authorizations,
        IEnumerable<IRequestValidator<TestQuery>> validators)
        : RequestBaseExecution<TestQuery, TestQueryResult>(authorizations, validators)
    {
        public new TestQuery Request => base.Request;
        public new IApplicationExecution<TestQueryResult> SetRequest(TestQuery request) => base.SetRequest(request);
        public override Task<TestQueryResult> HandleInternalAsync(CancellationToken cancellationToken)
            => Task.FromResult(new TestQueryResult());
    }

    private sealed class StubTimeService(DateTime date) : ITimeService
    {
        public DateTime SystemDate() => date;
        public DateTimeOffset SystemDateOffset() => date;
    }

    private sealed class PassAuthorization : IRequestAuthorization<TestQuery>
    {
        public Task<IExecutionResultWithFailures<string>> AuthorizeAsync(TestQuery request, CancellationToken cancellationToken)
            => Task.FromResult<IExecutionResultWithFailures<string>>(ExecutionResultWithFailures<string>.Success());
    }

    private sealed class FailAuthorization(string reason) : IRequestAuthorization<TestQuery>
    {
        public Task<IExecutionResultWithFailures<string>> AuthorizeAsync(TestQuery request, CancellationToken cancellationToken)
            => Task.FromResult<IExecutionResultWithFailures<string>>(ExecutionResultWithFailures<string>.Failure(reason));
    }

    private sealed class PassValidator : IRequestValidator<TestQuery>
    {
        public Task<IExecutionResultWithFailures<string>> ValidateAsync(TestQuery request, CancellationToken cancellationToken)
            => Task.FromResult<IExecutionResultWithFailures<string>>(ExecutionResultWithFailures<string>.Success());
    }

    private sealed class FailValidator(string reason) : IRequestValidator<TestQuery>
    {
        public Task<IExecutionResultWithFailures<string>> ValidateAsync(TestQuery request, CancellationToken cancellationToken)
            => Task.FromResult<IExecutionResultWithFailures<string>>(ExecutionResultWithFailures<string>.Failure(reason));
    }
}
