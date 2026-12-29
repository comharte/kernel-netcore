# Comharte.Kernel.Components — ExecutionMetadata

Scoped execution context providing request tracing identifiers (request ID, correlation ID, causation ID) and arbitrary key-value metadata for the lifetime of a single request or operation.

## Registration

Call `AddExecution` on `IServiceCollection` during app startup:

```csharp
services.AddExecution();
```

`AddExecution` is guard-registered — calling it more than once throws `ConfigurationException`.

Two scoped services are registered:
- `IExecutionMetadataProvider` — initialises and retrieves the current metadata
- `IExecutionMetadata` → resolves `IExecutionMetadataProvider.GetCurrent()` at resolution time

## Initialisation

Initialise the metadata for the current scope (e.g. in middleware) by calling `Initialize` on `IExecutionMetadataProvider`:

```csharp
_executionMetadataProvider.Initialize(new ExecutionMetadataInitializationRequest
{
    CorrelationId = httpContext.Request.Headers["X-Correlation-Id"],
    RequestId     = httpContext.TraceIdentifier,
    CausationId   = httpContext.Request.Headers["X-Causation-Id"],
});
```

If `CorrelationId` or `RequestId` are `null` or not provided, a new `Guid` is generated automatically. `CausationId` defaults to an empty string.

Calling `Initialize` a second time within the same scope throws `InternalServiceException`.

## GetCurrent

`GetCurrent` returns the current metadata. If `Initialize` has not been called yet it auto-initialises with generated IDs and an empty metadata dictionary — useful for scopes that do not pass through HTTP middleware (background jobs, tests).

```csharp
var meta = _executionMetadataProvider.GetCurrent();
Console.WriteLine(meta.CorrelationId);
```

## IExecutionMetadata

`IExecutionMetadata` extends `IReadOnlyDictionary<string, StringValues>`. The dictionary contains the custom metadata entries supplied via `ExecutionMetadataInitializationRequest.Metadata`.

| Property | Type | Description |
|---|---|---|
| `RequestId` | `string` | Unique identifier for this request; auto-generated if not provided |
| `CorrelationId` | `string` | Trace correlation ID propagated across service boundaries; auto-generated if not provided |
| `CausationId` | `string` | ID of the event or request that caused this one; empty string if not provided |
| `Protocol` | `string` | Transport protocol (e.g. `"http"`, `"servicebus"`); empty string if not provided |
| `RequestType` | `string` | Name of the request type being processed; empty string if not provided |

Injecting `IExecutionMetadata` directly resolves the current value at DI resolution time via `GetCurrent()`.

## ExecutionMetadataInitializationRequest

| Property | Type | Default | Description |
|---|---|---|---|
| `CorrelationId` | `string?` | new Guid | Correlation ID to propagate |
| `RequestId` | `string?` | new Guid | Unique request identifier |
| `CausationId` | `string?` | `""` | Causation identifier |
| `Protocol` | `string?` | `""` | Transport protocol (e.g. `"http"`, `"servicebus"`) |
| `RequestType` | `string?` | `""` | Name of the request type being processed |
| `Metadata` | `Dictionary<string, StringValues>` | `[]` | Additional arbitrary key-value pairs — **copied on construction**, mutations to the source dictionary after initialisation have no effect |
