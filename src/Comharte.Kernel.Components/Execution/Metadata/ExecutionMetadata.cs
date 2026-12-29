namespace Comharte.Kernel.Components.Execution.Metadata;

internal class ExecutionMetadata : IExecutionMetadata
{
    private readonly string _correlationId;

    private readonly string _requestId;

    private readonly string _causationId;

    private readonly Dictionary<string, StringValues> _metadata = [];

    private readonly string _protocol;

    private readonly string _requestType;

    public ExecutionMetadata(ExecutionMetadataInitializationRequest request)
    {
        _correlationId = request.CorrelationId ?? Guid.NewGuid().ToString();
        _requestId = request.RequestId ?? Guid.NewGuid().ToString();
        _causationId = request.CausationId ?? string.Empty;
        _metadata = new Dictionary<string, StringValues>(request.Metadata);
        _protocol = request.Protocol ?? string.Empty;
        _requestType = request.RequestType ?? string.Empty;
    }

    public StringValues this[string key] => _metadata[key];

    public string RequestId => _requestId;

    public string Protocol => _protocol;

    public string RequestType => _requestType;

    public string CorrelationId => _correlationId;

    public string CausationId => _causationId;

    public IEnumerable<string> Keys => _metadata.Keys;

    public IEnumerable<StringValues> Values => _metadata.Values;

    public int Count => _metadata.Count;

    public bool ContainsKey(string key)
        => _metadata.ContainsKey(key);

    public IEnumerator<KeyValuePair<string, StringValues>> GetEnumerator()
        => _metadata.GetEnumerator();

    public bool TryGetValue(string key, [MaybeNullWhen(false)] out StringValues value)
        => _metadata.TryGetValue(key, out value);

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable)_metadata).GetEnumerator();
}
