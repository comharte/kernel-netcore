namespace Comharte.Kernel.Components.Http.WellKnownHeaders;

public class DefaultHttpWellKnownHeaders : IHttpWellKnownHeaders, IHttpWellKnownProtectedHeaders
{
    public static readonly IReadOnlyCollection<string> Protected =
    [
        "authorization",
        "cookie",
        "set-cookie",
        "proxy-authorization",
        "www-authenticate",
        "proxy-authenticate",
    ];

    public static readonly IReadOnlyCollection<string> CorrelationId =
    [
        "x-correlation-id",
        "x-correlationid",
        "xcorrelationid",
        "correlation-id",
        "correlationid",
        "x-trace-id",
        "x-traceid",
        "xtraceid",
        "trace-id",
        "traceid",
    ];

    public static readonly IReadOnlyCollection<string> RequestId =
    [
        "x-request-id",
        "x-requestid",
        "xrequestid",
        "request-id",
        "requestid"
    ];

    public static readonly IReadOnlyCollection<string> CausationId =
    [
        "x-causation-id",
        "x-causationid",
        "xcausationid",
        "causation-id",
        "causationid"
    ];

    public static bool TryFind(IHeaderDictionary request, IReadOnlyCollection<string> headerNames, [MaybeNullWhen(false)] out string value)
    {
        foreach (var headerName in headerNames)
        {
            if (request.TryGetValue(headerName, out var headerValues) && !string.IsNullOrWhiteSpace(headerValues))
            {
                value = headerValues.ToString();
                return true;
            }
        }
        value = null;
        return false;
    }

    public bool TryFindCausationId(IHeaderDictionary request, [MaybeNullWhen(false)] out string causationId)
        => TryFind(request, CausationId, out causationId);

    public bool TryFindCorrelationId(IHeaderDictionary request, [MaybeNullWhen(false)] out string correlationId)
        => TryFind(request, CorrelationId, out correlationId);

    public bool TryFindRequestId(IHeaderDictionary request, [MaybeNullWhen(false)] out string requestId)
        => TryFind(request, RequestId, out requestId);

    public bool IsProtected(string headerName)
        => Protected.Contains(headerName, StringComparer.OrdinalIgnoreCase);
}