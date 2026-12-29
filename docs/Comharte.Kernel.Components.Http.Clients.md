# Comharte.Kernel.Components — Http.Clients

Named HTTP client factory with per-client configuration, resilience pipelines, and delegating handler support.

## Registration

Call `AddHttpClients` on `IServiceCollection` during app startup:

```csharp
services.AddHttpClients(configuration);
```

With delegating handlers:

```csharp
services.AddHttpClients(configuration, options =>
{
    options.AddDelegatingHandler<AuthHandler>();                    // applied to all clients
    options.AddDelegatingHandler<LoggingHandler>("payments-api");  // dedicated to one client
});
```

`AddHttpClients` is guard-registered — calling it more than once throws `ConfigurationException`.

If the `HttpClientsConfiguration` section is absent from `IConfiguration`, registration succeeds silently and no HTTP clients are configured. The component is fully opt-in via configuration.

## Configuration

Add an `HttpClientsConfiguration` section to `appsettings.json`. Each key names a client and maps to an `HttpClientConfiguration` object:

```json
{
  "HttpClients": {
    "payments-api": {
      "BaseAddress": "https://payments.internal/",
      "Scope": "payments",
      "Route": "/api/v1",
      "Timeout": 5000
    },
    "notifications-api": {
      "BaseAddress": "https://notifications.internal/",
      "Scope": "notifications",
      "Route": "/api/v1",
      "ByPassServerCertificatValidation": false,
      "CustomResilience": {
        "Timeout": 3000,
        "MaxRetryAttempts": 3,
        "RetryDelay": 200,
        "UseJitter": true,
        "CircuitBreaker": true
      }
    }
  }
}
```

### HttpClientConfiguration

| Field | Type | Description |
|---|---|---|
| `BaseAddress` | `string` | Base URI for the client |
| `Scope` | `string` | OAuth/token scope used by auth handlers |
| `Authorization` | `string?` | Static authorization header value |
| `Route` | `string` | Base route appended to `BaseAddress` |
| `Timeout` | `int?` | Request timeout in milliseconds |
| `ByPassServerCertificatValidation` | `bool?` | Disables TLS certificate validation — development only |
| `CustomResilience` | `CustomResilience?` | Custom resilience pipeline; omit to use the standard pipeline |

### CustomResilience

When `CustomResilience` is omitted, `AddStandardResilienceHandler()` is applied. When provided, a custom pipeline is built:

| Field | Type | Description |
|---|---|---|
| `Timeout` | `int` | Overall timeout in milliseconds |
| `MaxRetryAttempts` | `int` | Maximum retry count |
| `RetryDelay` | `int` | Base retry delay in milliseconds (exponential backoff) |
| `UseJitter` | `bool` | Adds jitter to retry delays |
| `CircuitBreaker` | `bool` | Enables circuit breaker with default options |

## Delegating Handlers

Handlers can be registered globally (applied to every client) or scoped to a specific client by passing its key:

```csharp
options.AddDelegatingHandler<THandler>();                        // global
options.AddDelegatingHandler<THandler>("client-key");           // dedicated

options.AddDelegatingHandler(() => new THandler(dep));          // factory overload
options.AddDelegatingHandler(() => new THandler(dep), "key");   // factory + dedicated
```

Type-registered handlers (`AddDelegatingHandler<THandler>()`) are registered as `Transient` in the DI container automatically.
