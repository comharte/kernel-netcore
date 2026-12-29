namespace Comharte.Kernel.Components.Tests.Unit.Agents.Execution.Metadata;

public class ExecutionMetadataTests
{
    // ── Copy-on-construct ─────────────────────────────────────────────────

    [Fact]
    public void Initialize_MutatingSourceDictionaryAfterConstruction_DoesNotAffectMetadata()
    {
        var provider = new ExecutionMetadataProvider();
        var source = new Dictionary<string, StringValues> { ["key"] = "original" };
        var metadata = provider.Initialize(new ExecutionMetadataInitializationRequest { Metadata = source });

        source["key"] = "mutated";

        Assert.Equal("original", metadata["key"].ToString());
    }

    [Fact]
    public void Initialize_AddingToSourceDictionaryAfterConstruction_DoesNotAffectMetadata()
    {
        var provider = new ExecutionMetadataProvider();
        var source = new Dictionary<string, StringValues>();
        var metadata = provider.Initialize(new ExecutionMetadataInitializationRequest { Metadata = source });

        source["new-key"] = "value";

        Assert.False(metadata.ContainsKey("new-key"));
    }
}
