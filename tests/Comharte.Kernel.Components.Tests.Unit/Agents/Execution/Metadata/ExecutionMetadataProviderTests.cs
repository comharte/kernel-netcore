namespace Comharte.Kernel.Components.Tests.Unit.Agents.Execution.Metadata;

public class ExecutionMetadataProviderTests
{
    private static ExecutionMetadataProvider CreateProvider() => new();

    [Fact]
    public void Initialize_WithAllValues_SetsPropertiesFromRequest()
    {
        var provider = CreateProvider();
        var correlationId = Guid.NewGuid().ToString();
        var requestId = Guid.NewGuid().ToString();
        var causationId = Guid.NewGuid().ToString();

        var result = provider.Initialize(new ExecutionMetadataInitializationRequest
        {
            CorrelationId = correlationId,
            RequestId = requestId,
            CausationId = causationId,
        });

        Assert.Equal(correlationId, result.CorrelationId);
        Assert.Equal(requestId, result.RequestId);
        Assert.Equal(causationId, result.CausationId);
    }

    [Fact]
    public void Initialize_NullCorrelationId_GeneratesGuid()
    {
        var provider = CreateProvider();

        var result = provider.Initialize(new ExecutionMetadataInitializationRequest
        {
            CorrelationId = null,
        });

        Assert.True(Guid.TryParse(result.CorrelationId, out _));
    }

    [Fact]
    public void Initialize_NullRequestId_GeneratesGuid()
    {
        var provider = CreateProvider();

        var result = provider.Initialize(new ExecutionMetadataInitializationRequest
        {
            RequestId = null,
        });

        Assert.True(Guid.TryParse(result.RequestId, out _));
    }

    [Fact]
    public void Initialize_NullCausationId_DefaultsToEmptyString()
    {
        var provider = CreateProvider();

        var result = provider.Initialize(new ExecutionMetadataInitializationRequest
        {
            CausationId = null,
        });

        Assert.Equal(string.Empty, result.CausationId);
    }

    [Fact]
    public void Initialize_WithMetadata_ExposedViaDictionary()
    {
        var provider = CreateProvider();

        var result = provider.Initialize(new ExecutionMetadataInitializationRequest
        {
            Metadata = new() { ["trace"] = "abc" }
        });

        Assert.True(result.ContainsKey("trace"));
        Assert.Equal("abc", result["trace"].ToString());
    }

    [Fact]
    public void Initialize_CalledTwice_ThrowsInternalServiceException()
    {
        var provider = CreateProvider();
        provider.Initialize(new ExecutionMetadataInitializationRequest());

        Assert.Throws<InternalServiceException>(() =>
            provider.Initialize(new ExecutionMetadataInitializationRequest()));
    }

    [Fact]
    public void GetCurrent_BeforeInitialize_AutoInitialisesWithGeneratedIds()
    {
        var provider = CreateProvider();

        var result = provider.GetCurrent();

        Assert.True(Guid.TryParse(result.CorrelationId, out _));
        Assert.True(Guid.TryParse(result.RequestId, out _));
        Assert.Equal(string.Empty, result.CausationId);
    }

    [Fact]
    public void GetCurrent_AfterInitialize_ReturnsSameInstance()
    {
        var provider = CreateProvider();
        var initialised = provider.Initialize(new ExecutionMetadataInitializationRequest
        {
            CorrelationId = "fixed-id"
        });

        var current = provider.GetCurrent();

        Assert.Same(initialised, current);
        Assert.Equal("fixed-id", current.CorrelationId);
    }

    [Fact]
    public void GetCurrent_CalledMultipleTimes_ReturnsSameInstance()
    {
        var provider = CreateProvider();

        var first = provider.GetCurrent();
        var second = provider.GetCurrent();

        Assert.Same(first, second);
    }

    [Fact]
    public void Initialize_EmptyMetadata_DictionaryCountIsZero()
    {
        var provider = CreateProvider();

        var result = provider.Initialize(new ExecutionMetadataInitializationRequest());

        Assert.Empty(result);
    }

    [Fact]
    public void Initialize_MultipleMetadataEntries_AllExposed()
    {
        var provider = CreateProvider();

        var result = provider.Initialize(new ExecutionMetadataInitializationRequest
        {
            Metadata = new()
            {
                ["key1"] = "value1",
                ["key2"] = "value2",
            }
        });

        Assert.Equal(2, result.Count);
        Assert.Equal("value1", result["key1"].ToString());
        Assert.Equal("value2", result["key2"].ToString());
    }
}
