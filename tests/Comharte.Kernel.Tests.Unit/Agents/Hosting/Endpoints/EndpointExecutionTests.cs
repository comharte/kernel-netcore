namespace Comharte.Kernel.Tests.Unit.Hosting.Endpoints;

public class EndpointExecutionTests
{
    private static EndpointExecution<TestRequest, TestResponse> Make(
        Func<TestRequest, TestResponse>? handler = null,
        Exception? throws = null)
        => new(new StubProcessor(handler, throws));

    private static async Task<(int StatusCode, JsonDocument Body)> ExecuteAsync(IResult result)
    {
        var services = new ServiceCollection();
        services.AddOptions();
        services.AddLogging();
        services.Configure<JsonOptions>(o =>
            o.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase);
        var sp = services.BuildServiceProvider();

        var ctx = new DefaultHttpContext();
        ctx.RequestServices = sp;
        ctx.Response.Body = new MemoryStream();
        await result.ExecuteAsync(ctx);
        ctx.Response.Body.Seek(0, SeekOrigin.Begin);
        return (ctx.Response.StatusCode, await JsonDocument.ParseAsync(ctx.Response.Body));
    }

    // ── SuppressTransaction ───────────────────────────────────────────────

    [Fact]
    public void SuppressTransaction_DefaultValue_IsFalse()
    {
        var execution = Make(handler: _ => new TestResponse("ok"));

        Assert.False(execution.SuppressTransaction);
    }

    // ── Success ───────────────────────────────────────────────────────────

    [Fact]
    public async Task ExecuteAsync_Success_Returns200()
    {
        var execution = Make(handler: _ => new TestResponse("ok"));

        var result = await execution.ExecuteAsync(null!, new TestRequest(), ApplicationContext.Create(new ApplicationContextBuilderRequest { SuppressTransaction = false, IsExecutionRequired = true }), NullLogger.Instance, CancellationToken.None);
        var (statusCode, _) = await ExecuteAsync(result);

        Assert.Equal(StatusCodes.Status200OK, statusCode);
    }

    // ── Error status codes ────────────────────────────────────────────────

    [Fact]
    public async Task ExecuteAsync_InvalidRequestException_Returns400()
    {
        var execution = Make(throws: new InvalidRequestException("INVALID_REQUEST"));

        var result = await execution.ExecuteAsync(null!, new TestRequest(), ApplicationContext.Create(new ApplicationContextBuilderRequest { SuppressTransaction = false, IsExecutionRequired = true }), NullLogger.Instance, CancellationToken.None);
        var (statusCode, _) = await ExecuteAsync(result);

        Assert.Equal(StatusCodes.Status400BadRequest, statusCode);
    }

    [Fact]
    public async Task ExecuteAsync_AccessDeniedException_Returns403()
    {
        var execution = Make(throws: new AccessDeniedException("ACCESS_DENIED"));

        var result = await execution.ExecuteAsync(null!, new TestRequest(), ApplicationContext.Create(new ApplicationContextBuilderRequest { SuppressTransaction = false, IsExecutionRequired = true }), NullLogger.Instance, CancellationToken.None);
        var (statusCode, _) = await ExecuteAsync(result);

        Assert.Equal(StatusCodes.Status403Forbidden, statusCode);
    }

    [Fact]
    public async Task ExecuteAsync_NotFoundException_Returns404()
    {
        var execution = Make(throws: new NotFoundException("ORDER_NOT_FOUND"));

        var result = await execution.ExecuteAsync(null!, new TestRequest(), ApplicationContext.Create(new ApplicationContextBuilderRequest { SuppressTransaction = false, IsExecutionRequired = true }), NullLogger.Instance, CancellationToken.None);
        var (statusCode, _) = await ExecuteAsync(result);

        Assert.Equal(StatusCodes.Status404NotFound, statusCode);
    }

    [Fact]
    public async Task ExecuteAsync_ServiceException_Returns500()
    {
        var execution = Make(throws: new ServiceException("DOMAIN_ERROR"));

        var result = await execution.ExecuteAsync(null!, new TestRequest(), ApplicationContext.Create(new ApplicationContextBuilderRequest { SuppressTransaction = false, IsExecutionRequired = true }), NullLogger.Instance, CancellationToken.None);
        var (statusCode, _) = await ExecuteAsync(result);

        Assert.Equal(StatusCodes.Status500InternalServerError, statusCode);
    }

    [Fact]
    public async Task ExecuteAsync_UnexpectedException_Returns500()
    {
        var execution = Make(throws: new InvalidOperationException("unexpected"));

        var result = await execution.ExecuteAsync(null!, new TestRequest(), ApplicationContext.Create(new ApplicationContextBuilderRequest { SuppressTransaction = false, IsExecutionRequired = true }), NullLogger.Instance, CancellationToken.None);
        var (statusCode, _) = await ExecuteAsync(result);

        Assert.Equal(StatusCodes.Status500InternalServerError, statusCode);
    }

    // ── FailureResponse body ──────────────────────────────────────────────

    [Fact]
    public async Task ExecuteAsync_ServiceException_BodyContainsCodeAndMessage()
    {
        var execution = Make(throws: new InvalidRequestException("FIELD_REQUIRED"));

        var result = await execution.ExecuteAsync(null!, new TestRequest(), ApplicationContext.Create(new ApplicationContextBuilderRequest { SuppressTransaction = false, IsExecutionRequired = true }), NullLogger.Instance, CancellationToken.None);
        var (_, body) = await ExecuteAsync(result);

        var root = body.RootElement;
        Assert.Equal("FIELD_REQUIRED", root.GetProperty("code").GetString());
        Assert.Equal("FIELD_REQUIRED", root.GetProperty("message").GetString());
    }

    [Fact]
    public async Task ExecuteAsync_ServiceExceptionWithParameters_ParametersMappedToBody()
    {
        var execution = Make(throws: new NotFoundException("Order", 42));

        var result = await execution.ExecuteAsync(null!, new TestRequest(), ApplicationContext.Create(new ApplicationContextBuilderRequest { SuppressTransaction = false, IsExecutionRequired = true }), NullLogger.Instance, CancellationToken.None);
        var (_, body) = await ExecuteAsync(result);

        var parameters = body.RootElement.GetProperty("parameters");
        Assert.Equal("42", parameters.GetProperty("Identifier")[0].GetString());
    }

    [Fact]
    public async Task ExecuteAsync_UnexpectedException_BodyCodeIsTypeName()
    {
        var execution = Make(throws: new InvalidOperationException("boom"));

        var result = await execution.ExecuteAsync(null!, new TestRequest(), ApplicationContext.Create(new ApplicationContextBuilderRequest { SuppressTransaction = false, IsExecutionRequired = true }), NullLogger.Instance, CancellationToken.None);
        var (_, body) = await ExecuteAsync(result);

        Assert.Equal("InvalidOperationException", body.RootElement.GetProperty("code").GetString());
        Assert.Equal("boom", body.RootElement.GetProperty("message").GetString());
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    public record TestRequest;
    public record TestResponse(string Value);

    private sealed class StubProcessor(
        Func<TestRequest, TestResponse>? handler = null,
        Exception? throws = null) : IEndpointExecutionProcessor<TestRequest, TestResponse>
    {
        public Task<TestResponse> ProcessAsync(IApplication application, TestRequest request, ApplicationContext context, CancellationToken ct)
            => throws is not null
                ? Task.FromException<TestResponse>(throws)
                : Task.FromResult(handler!(request));
    }
}
