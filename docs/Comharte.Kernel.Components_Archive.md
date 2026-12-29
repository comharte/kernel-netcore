# Comharte.Kernel.Components

Utility component library providing reusable, infrastructure-level building blocks for Kernel services and applications.

## Purpose

`Comharte.Kernel.Components` is a horizontal utility library — it has no business logic of its own. It exposes ready-to-use abstractions and implementations for common cross-cutting concerns, designed to be consumed by both Kernel-based client apps and standalone services.

## Components

| Component | Registration | Doc |
|---|---|---|
| `Logger` | `AddKernelLogger()` | [→](Comharte.Kernel.Components.Logger.md) |
| `Identity` | `AddIdentity()` | [→](Comharte.Kernel.Components.Identity.md) |
| `ExecutionMetadata` | `AddExecution()` | [→](Comharte.Kernel.Components.ExecutionMetadata.md) |
| `Http.Clients` | `AddHttpClients()` | [→](Comharte.Kernel.Components.Http.Clients.md) |
| `Http.WellKnownHeaders` | `AddHttpWellKnownHeadersDefaultsIfNotRegistered()` | see below |
| `Repository` | `AddRepository()` | [→](Comharte.Kernel.Components.Repository.md) |
| `Cache` | `AddInMemoryCache()` / `AddDistributedCache()` | [→](Comharte.Kernel.Components.Cache.md) |
| `Azure.Identity` | `AddAzureIdentity()` | [→](Comharte.Kernel.Components.Azure.Identity.md) |
| `Azure.KeyVault` | `AddAzureKeyVaultConfiguration()` | [→](Comharte.Kernel.Components.Azure.KeyVault.md) |
| `Azure.AppConfiguration` | `AddAzureAppConfiguration()` | [→](Comharte.Kernel.Components.Azure.AppConfiguration.md) |
| `Azure.ServiceBus` | `AddAzureServiceBus()` / `RunAzureServiceBus()` | [→](Comharte.Kernel.Components.Azure.ServiceBus.md) |
| `Azure.ComponentCachedFactory` | (abstract base `ComponentCachedFactory<T, TKey>`) | — |
| `Threading` | `AddThreading()` | [→](Comharte.Kernel.Components.Threading.md) |
| `Time` | `AddTime()` | [→](Comharte.Kernel.Components.Time.md) |

## Structure

```
Comharte.Kernel.Components
├── Shared/
│   ├── Exceptions/         # ConfigurationException, InternalServiceException, etc.
│   └── Extensions/         # TryGetSectionValue<T>, ThrowIfRegistered<T>, etc.
├── Logger/
├── Identity/
├── ExecutionMetadata/
├── Http/
│   ├── Clients/
│   └── WellKnownHeaders/
├── Repository/
│   ├── Database/
│   ├── EntityTracker/
│   ├── Events/
│   └── StorageGateway/
├── Cache/
├── Collections/
├── Threading/
│   └── Schedulers/
├── Time/
└── Azure/
    ├── ComponentCachedFactory.cs
    ├── Identity/
    ├── KeyVault/
    ├── AppConfiguration/
    └── ServiceBus/
        ├── Clients/
        ├── Senders/
        └── Processor/
```

## Http.WellKnownHeaders

Abstractions and defaults for reading and protecting well-known HTTP headers.

### Registration

```csharp
services.AddHttpWellKnownHeadersDefaultsIfNotRegistered();
```

Registers `DefaultHttpWellKnownHeaders` as a singleton backing both `IHttpWellKnownHeaders` and `IHttpWellKnownProtectedHeaders`. If either interface is already registered (custom implementation), that registration is preserved.

### IHttpWellKnownHeaders

Provides `TryFind*` methods that resolve header values across all known aliases for each well-known header:

| Method | Aliases checked |
|---|---|
| `TryFindCorrelationId` | `x-correlation-id`, `x-correlationid`, `x-trace-id`, `trace-id`, `correlationid`, … |
| `TryFindRequestId` | `x-request-id`, `x-requestid`, `request-id`, `requestid`, … |
| `TryFindCausationId` | `x-causation-id`, `x-causationid`, `causation-id`, `causationid`, … |

### IHttpWellKnownProtectedHeaders

```csharp
bool IsProtected(string headerName);
```

Returns `true` for headers that must never be forwarded into metadata or logs. `DefaultHttpWellKnownHeaders` blocks: `authorization`, `cookie`, `set-cookie`, `proxy-authorization`, `www-authenticate`, `proxy-authenticate`. Matching is **case-insensitive**.

Implement and register `IHttpWellKnownProtectedHeaders` before calling `AddHttpWellKnownHeadersDefaultsIfNotRegistered` to supply a custom blocklist.

## Design Principles

- All components are **opt-in** — consumers reference only what they need
- Abstractions are defined as interfaces; implementations are registered via extension methods on `IServiceCollection` or `IHostApplicationBuilder`
- No dependency on `Comharte.Kernel` — this library is a leaf dependency
- **Components may only depend on `Shared`** — cross-component dependencies are forbidden; all shared primitives (exceptions, extensions, base types) live exclusively in `Shared/`, keeping each component isolated and preventing hidden coupling
- Azure components that add `IConfiguration` sources use `IHostApplicationBuilder`; those that register services use `IServiceCollection`
- Azure components are opt-in via configuration — missing section = silent no-op; present but invalid = `ConfigurationException`

```
Component A  ──►  Shared  ◄──  Component B
```
