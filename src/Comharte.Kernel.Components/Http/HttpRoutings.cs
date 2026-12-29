namespace Comharte.Kernel.Components.Http;

public class HttpRoutings
{
    public const string ENDPOINT_GROUP_KEY = "{group}";

    public const string ENDPOINT_ACTION_KEY = "{action}";

    public static string DEFAULT_ROUTE { get; set; } = $"/{ENDPOINT_GROUP_KEY}/{ENDPOINT_ACTION_KEY}";

    public const string SYSTEM_GROUP_NAME = "system";

    public const string INTERNAL_ROUTE_PREFIX = "/internal";

    public static string GetRoute(string action, string? group = null)
        => DEFAULT_ROUTE
        .Replace(ENDPOINT_GROUP_KEY, group ?? string.Empty)
        .Replace(ENDPOINT_ACTION_KEY, action)
        .Replace("//", "/");

    public static string GetSystemRoute(string action)
        => GetRoute(action, SYSTEM_GROUP_NAME);

    public static string GetSystemRoute<TRequest>()
        => GetRoute(typeof(TRequest).Name, SYSTEM_GROUP_NAME);

    public static string GetServiceRoute(string action, string? group = null)
        => GetRoute(action, group);

    public static string GetServiceRoute<TRequest>(string? group = null)
        => GetServiceRoute(typeof(TRequest).Name, group);

    public static string GetServiceInternalRoute(string route)
        => $"{INTERNAL_ROUTE_PREFIX}/{route}".Replace("//", "/");
}