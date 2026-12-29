# Kernel

Core library for Kernel client applications. Provides the structural foundation following Clean Architecture principles — enforcing layer separation, dependency direction, and providing base types, interfaces, and bootstrapping infrastructure.

```
Comharte.Kernel
├── Application     # Use cases — commands, queries (CQRS), handlers, validators, authorizers
├── Domain          # Enterprise business rules — entities, value objects, domain events, aggregates
├── Hosting         # Composition root — DI wiring, configuration, app startup extensions
├── Infrastructure  # Technical implementations — persistence, messaging, external service adapters
├── Modules         # Module system — built-in and custom modules for the registration pipeline
└── ServiceRunner   # Entry point — mode resolution, host creation, module pipeline orchestration
```

---

## Application

- **Description:** Provides the application layer entry point (`IApplication`) that orchestrates request processing — authorisation, idempotency check, validation, transaction, handler execution, audit, event persistence, and event publishing — in a fixed pipeline. Supports typed requests with responses (`IRequest<TResponse>`), void requests (`IRequest`), and raw binary payloads dispatched by request type name. Handlers, authorizers, and validators are auto-registered from configured assemblies at startup.
- **Dependencies:** Components.Cache (`IDistributedCache` required for idempotency orchestrator)
- **Registration:** auto (`AddApplication` via `KernelModule`)
  - Configure application assemblies via `ApplicationRegistration.Options` to enable handler auto-registration
  - Configure idempotency behaviour via `IdempotencyOptions`
- **Handler interfaces:**
  - `ICommandHandler<TCommand>` — handles a void command
  - `IQueryHandler<TQuery, TQueryResult>` — handles a query and returns a result
  - `INotificationHandler<TNotification>` — handles a notification (void, fire-and-forget style)
  - `IRequestHandler<TRequest, TResponse>` / `IRequestHandler<TRequest>` — base handler interfaces
  - `IRequestAuthorization<TRequest>` — authorises a request before execution
  - `IRequestValidator<TRequest>` — validates a request before execution
- **`IApplicationWorker`:** singleton entry point for worker services and other non-HTTP callers; wraps `IApplication` with context building
- **`ApplicationContext`:** per-request context carrying `SuppressTransaction` and `IsExecutionRequired` flags, built via `IApplicationContextBuilder`

---

## Domain

- **Description:** Provides the domain building blocks for DDD-style aggregates, entities, guards, events, and exceptions
- **Dependencies:** none
- **Registration:** none — pure domain types, no DI registration required

### Aggregates

- `AggregateRoot` — base class for aggregate roots; provides a `GlobalId` (`Guid`), a `DomainEventStore` for raising domain events with priority ordering (`HIGH`, `DEFAULT`, `LAST`), and virtual lifecycle hooks (`OnCreate`, `OnModify`, `OnDelete`)

### Entity Interfaces

| Interface | Description |
|---|---|
| `IHasId` | Integer surrogate key (`Id`) |
| `IHasGlobalId` | Stable external `Guid` identifier (`GlobalId`) |
| `IHasUniqueCode` | Business-level unique string code (`UniqueCode`) |
| `IHasAudit` | Audit trail (`CreatedBy`, `CreatedAt`, `ModifiedBy`, `ModifiedAt`, `IsDeleted`) via `Audit` value object |

### Guards

Value objects that validate on construction and implicitly convert to/from their primitive types. Throw `DomainException` with a structured code on violation.

| Guard | Max length | Validation |
|---|---|---|
| `NameGuard` | 255 | Non-empty string |
| `LongNameGuard` | 900 | Non-empty string |
| `CodeGuard` | 64 | Valid code format (`CodeValidation`) |
| `UniqueCodeGuard` | 64 | Valid code format + uniqueness flag must be `true` |
| `GlobalIdGuard` | — | Non-empty `Guid` |

### Exceptions

- `DomainException` — carries a structured string `Code` (e.g. `NAME_EMPTY`, `INVALID_CODE`); thrown by guards and domain rules

---

## Hosting

- **Description:** Provides the hosting layer for HTTP endpoints and background worker services — including endpoint registration, authentication, authorisation, CORS, OpenAPI metadata, and worker scheduling
- **Dependencies:** none
- **Registration:** auto (`AddEndpoints` / `AddWorkerServices` / `RegisterEndpoints` via `KernelServerModule` / `KernelWorkerModule`)
  - Configure hosting assemblies via `HostingRegistration.Options` to enable `IEndpoint`, `IEndpointGroup`, and `WorkerService` auto-registration
  - Configure authorisation policies via `HostingRegistration.Options.AuthorizationPolicies`

### Authentication & Authorisation

- JWT Bearer authentication configured per named scheme via `EndpointConfiguration.Authentication.Bearer`
- Built-in policies: `Anonymous`, `BasicAuthentication`, `BasicRole`, `Role`
- Custom policies registered via `AuthorizationPolicyCollection` using either `AuthorizationPolicyBuilder` or `AuthorizationHandlerContext` delegates

### CORS

Configured via `EndpointConfiguration.Cors` — supports allowed origins (`*` for any), methods, headers, credentials, exposed headers, and preflight max age.

### Endpoints

- **`IEndpoint`** — implement to register a single HTTP endpoint; auto-registered from hosting assemblies
- **`EndpointGroup`** — groups related endpoints under a common route prefix with a shared default authorisation policy; implement `IEndpointGroup` and add endpoints via `AddEndpoint<THostingRequest>`
- **`EndpointsOptions`** — controls whether internal routing (service-internal `POST` mirror routes) is enabled (`InternalRoutingEnabled`, default `true`)
- **Binding types:** `FromBody`, `AsParameters`, `Custom`

### OpenAPI Metadata

Configured via `EndpointConfiguration.Metadata` — title, version, description, contact, and license. Enabled when `IsEnabled = true`; maps OpenAPI endpoint automatically.

### System Endpoints

Controlled via `EndpointConfiguration.SystemEndpoints`:

| Endpoint | Path | Default |
|---|---|---|
| Ping | `/_system/ping` | Enabled |
| Health Check | `/_system/health`, `/healthz` | Enabled |
| Version | `/_system/version` | Disabled |

All system endpoints respect `AllowAnonymous` (default `true`); when `false` they require `BasicAuthentication`.

### Worker Services

- **`WorkerService`** — base class for background workers (`BackgroundService`); exposes `IApplicationWorker`, `Scheduler`, `ExecuteTaskTimeout` (default 55s), and abstract `ExecuteTaskAsync`
- **`FibonacciBackoffWorkerServiceScheduler`** — `IWorkerServiceScheduler` implementation; fixed delay on success, Fibonacci back-off on error up to a configurable `maxErrorDelay` (default 1 hour)

### Configuration

```json
{
  "EndpointConfiguration": {
    "Authentication": {
      "Bearer": {
        "MyScheme": {
          "Authority": "https://login.microsoftonline.com/tenant-id/v2.0",
          "Audience": "api://my-client-id"
        }
      }
    },
    "Cors": {
      "IsEnabled": true,
      "AllowedOrigins": ["https://myapp.com"],
      "AllowedMethods": ["*"],
      "AllowedHeaders": ["*"]
    },
    "Metadata": {
      "IsEnabled": true,
      "Title": "My Service API",
      "Version": "v1"
    },
    "SystemEndpoints": {
      "PingEnabled": true,
      "HealthCheckEnabled": true,
      "VersionEnabled": true,
      "AllowAnonymous": true
    }
  }
}
```

---

## Infrastructure

- **Description:** Wires the kernel's infrastructure adapters — event service, file storage, entity tracker, and storage gateway — connecting the application layer to their underlying component implementations
- **Dependencies:** Components.Azure.BlobStorage (`IAzureBlobStorage`), Components.Azure.ServiceBus (`IAzureServiceBusSenderFactory`)
- **Registration:** auto (`AddInfrastructure` via `KernelModule`)
  - Configure infrastructure assemblies via `InfrastructureRegistration.Options` to enable `IEventRoutingBuilder` / `IEventSubjectBuilder` auto-registration

### Event Routing

Implement and register these abstract builders in infrastructure assemblies to control how events are routed to transports:

- **`EventRoutingBuilder`** — maps event types to one or more `EventRoute` destinations; implement `IEventRoutingBuilder` and add routes via `AddRoute` / `AddAzureServiceBusRoute`
- **`EventSubjectBuilder`** — maps event types to Service Bus subjects; implement `IEventSubjectBuilder`, override subjects via `AddSubject` / `ClearDefaultSubjects` (default subject is the event type name)

**Built-in Azure Service Bus routes** (`AzureServiceBusBuiltInRoutes`):

| Route | Path |
|---|---|
| `GlobalEvents` | Global domain events |
| `GlobalAuditEvents` | Global audit trail events |
| `GlobalProcessing` | Global processing events |
| `InternalProcessing` | Internal processing events |

### Event Service

Scoped per-request service that saves domain events to the outbox and publishes them to the configured transport after the transaction commits.

- **`IEventService`** — saves events from the domain event queue to the outbox and queues them for publishing
- **`IEventServiceWorker`** — singleton; dispatches queued events through all registered `IEventPublisher` instances, tracking success/failure back to the outbox
- **`EventServiceOptions`** — configures event service behaviour (must be set before the host starts):

| Mode | Persists to outbox | Publishes immediately |
|---|---|---|
| `SERVER` | Yes (status: Pending) | Yes |
| `WORKER` | Yes (status: Enqueued) | No |
| `SERVER_WITHOUT_OUTBOX` | No | Yes |

### IFiles

- Application-layer file abstraction — `UploadAsync`, `DownloadAsync`, `DeleteAsync` via `FilePath` (`Directory` + `FileGlobalId`)
- Backed by `IAzureBlobStorage` via `FilesAdapter`

---

## Modules

- **Description:** Provides the module system that plugs functionality into the `ServiceRunner` pipeline — including base classes, phase interfaces, and the built-in kernel modules
- **Dependencies:** none
- **Registration:** modules are passed to `ServiceRunner.WithModules(...)` before `Run()`

### Built-in Modules

| Module | Compatibility | Registers |
|---|---|---|
| `ComponentsModule` | Always | Time, Execution, Identity, Threading, Cache, HTTP clients, Azure Identity/Blob/ServiceBus, Repository |
| `KernelModule` | Always | Application layer, Infrastructure layer, Messaging |
| `KernelServerModule` | `mode.ServerEnabled` | HTTP endpoints (`AddEndpoints` / `RegisterEndpoints`) |
| `KernelWorkerModule` | `mode.WorkerEnabled` | Background workers (`AddWorkerServices`) |

All built-in modules are `internal`; they are automatically composed by `ServiceRunner`.

### Module Interfaces

| Interface | Phase | Purpose |
|---|---|---|
| `IServiceRunnerModule` | All three | Composite — inherits all three phase interfaces |
| `IServiceRunnerModuleCompatibility` | (all phases) | `IsCompatibleWith(ServiceMode)` — gate module execution by mode |
| `IServiceRunnerModuleHostConfiguration` | Host configuration | Configure `IHost` after build, before run |
| `IServiceRunnerModuleRegistrationOptionsBuilders` | Options | Configure option builders on `IServiceRegistrationOptionsRegistry` before service registration |
| `IServiceRunnerModuleServiceRegistration` | Service registration | Register services into `IServiceCollection` |

### ServiceRegistrationContext

Thread-safe context passed through all module phases.

- `IServiceRegistrationOptionsRegistry` (write) — `AddOptionsBuilder<TOptions>(Action<TOptions>)` — register a configuration delegate for a named options type; multiple builders for the same type are chained
- `IServiceRegistrationOptions` (read) — `GetOptionsBuilder<TOptions>()` — retrieve the composed delegate; `ILogger DiagnosticLogger` — logger for startup-time warnings
- `Mode` — the resolved `ServiceMode` for the current run

### ServiceRunnerModule

Base class for custom modules — all phase methods have virtual no-op defaults; `IsCompatibleWith` returns `true` by default.

```csharp
public class MyModule : ServiceRunnerModule
{
    public override void RegisterServices(
        IServiceCollection services,
        IConfiguration configuration,
        IServiceRegistrationOptions registrationOptions)
    {
        // register services here
    }
}
```

Pass to the runner: `ServiceRunner.Create(args).WithModules(new MyModule()).Run()`

---

## ServiceRunner

- **Description:** Entry point for starting a Kernel service — resolves the run mode, builds the host, orchestrates module registration in three ordered phases (options, services, host configuration), and runs the host
- **Dependencies:** none — composes all other kernel modules internally
- **Registration:** not applicable — `ServiceRunner` is the composition root, not a DI service

### ServiceMode

`ServiceMode` is a strongly-typed `Enumeration` that controls which kernel sub-systems are activated for a given process.

| Mode | `QueryEnabled` | `CommandEnabled` | `WorkerEnabled` |
|---|---|---|---|
| `HYBRID` | Yes | Yes | Yes |
| `SERVER` | Yes | Yes | No |
| `SERVER_COMMAND` | No | Yes | No |
| `SERVER_QUERY` | Yes | No | No |
| `UNKNOWN` | No | No | No |
| `WORKER` | No | No | Yes |

- `ServerEnabled` — computed: `QueryEnabled || CommandEnabled`; determines whether an HTTP host is built
- `Runnable` — computed: `WorkerEnabled || ServerEnabled`; `ServiceRunner` throws if not runnable
- `ServiceMode.Find(string? key)` — resolves a mode by key string; returns `UNKNOWN` if not found

### ServiceRunner

**Factory methods:**

- `ServiceRunner.Create(string[] args, params IConfigurationSource[] configurationSources)` — resolves `ServiceMode` from the `SERVICE_RUN_AS` environment variable
- `ServiceRunner.Create(ServiceMode runMode, string[] args, params IConfigurationSource[] configurationSources)` — explicit mode override

**Fluent configuration:**

- `WithModules(params IServiceRunnerModule[] modules)` — adds composite modules (all three phases)
- `WithModulesHostConfigurations(params IServiceRunnerModuleServiceRegistration[] modules)` — service-registration-only modules
- `WithModulesServiceRegistrations(params IServiceRunnerModuleHostConfiguration[] modules)` — host-configuration-only modules

**Startup sequence (`Run()`):**

1. Validate mode is runnable
2. Create `WebApplicationBuilder` (server modes) or `HostApplicationBuilder` (worker-only); apply configuration sources
3. Register logger; create `ServiceRegistrationContext` with mode and diagnostic logger
4. Enqueue priority built-in modules: `KernelServerModule` (if `ServerEnabled`), `KernelWorkerModule` (if `WorkerEnabled`)
5. **Options phase** — execute all `IServiceRunnerModuleRegistrationOptionsBuilders` (e.g. `ComponentsModule` wires Azure Identity credential to cache options)
6. **Service registration phase** — execute all `IServiceRunnerModuleServiceRegistration`; non-priority modules (`ComponentsModule`, `KernelModule`) enqueued here
7. Build host
8. **Host configuration phase** — execute all `IServiceRunnerModuleHostConfiguration` (e.g. `KernelServerModule` maps endpoints on `WebApplication`)
9. `host.RunAsync()`
