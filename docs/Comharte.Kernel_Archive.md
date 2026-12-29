# Comharte.Kernel

Core library for Kernel client applications. Provides the structural foundation following Clean Architecture principles.

## Purpose

`Comharte.Kernel` defines the architectural skeleton that client apps build on. It enforces layer separation, dependency direction, and provides base types, interfaces, and bootstrapping infrastructure so individual apps stay focused on their own domain logic.

## Entry point

```csharp
await ServiceRunner
    .Create(args)               // or .Create(ServiceMode.SERVER, args)
    .WithModules(new MyModule())
    .Run();
```

`ServiceRunner` reads the `SERVICE_RUN_AS` environment variable to determine the runtime mode when none is passed explicitly. It creates a `WebApplicationBuilder` for server modes and a `HostApplicationBuilder` for worker mode, then drives the module pipeline.

Built-in modules are registered automatically — `WithModules()` is for app-specific modules only. The built-in set runs in two phases:

| Phase | Modules | When |
|---|---|---|
| Before user modules | `KernelServerModule`, `KernelWorkerModule` | Constructor |
| After user modules | `ComponentsModule`, `KernelModule` | `Run()` |

| Module | Mode guard | Registers |
|---|---|---|
| `ComponentsModule` | always | `ITimeService`, `IExecutionMetadataProvider`, `IIdentityProvider` |
| `KernelModule` | always | `IApplication`, `IEntityTracker`, `IAzureServiceBusProcessorMessageHandler` |
| `KernelServerModule` | `ServerEnabled` | endpoints, auth, CORS, OpenAPI metadata |
| `KernelWorkerModule` | `WorkerEnabled` | `WorkerService`-derived hosted services |

### ServiceMode

A rich enum (`Enumeration` base) that describes what the service is running as:

| Mode | Server | Worker |
|---|---|---|
| `SERVER` | ✓ query + command | — |
| `SERVER_COMMAND` | ✓ command only | — |
| `SERVER_QUERY` | ✓ query only | — |
| `WORKER` | — | ✓ |
| `HYBRID` | ✓ query + command | ✓ |
| `UNKNOWN` | — | — (not runnable) |

`Find(key)` resolves by name, returning `UNKNOWN` for null or unrecognised keys.

### ServiceRegistrationContext

Passed through the module pipeline. Implements both `IServiceRegistrationOptionsProducer` (modules write options builders during `ConfigureRegistrationOptionsBuilders`) and `IServiceRegistrationOptionsConsumer` (modules read them during `RegisterServices` / `ConfigureHost`). Also exposes `Mode` and `DiagnosticLogger`.

### ServiceRunnerModule

Defined in `Comharte.Kernel.Modules`. Base class for modules. All methods are virtual no-ops; `IsCompatibleWith` returns `true` for every mode by default. Override selectively:

```csharp
public class MyModule : ServiceRunnerModule
{
    public override bool IsCompatibleWith(ServiceMode mode) => mode.ServerEnabled;

    public override void RegisterServices(
        IServiceCollection services, IConfiguration configuration,
        IServiceRegistrationOptionsConsumer optionHandler)
    {
        services.AddSingleton<IMyService, MyService>();
    }
}
```

## Architecture

The library is structured around four Clean Architecture layers, with dependencies flowing inward (Hosting → Infrastructure → Application → Domain):

```
Comharte.Kernel
├── Domain          # Enterprise business rules — entities, value objects, domain events, aggregates
├── Application     # Use cases — commands, queries (CQRS), handlers, DTOs, application interfaces
├── Infrastructure  # Technical implementations — persistence, messaging, external service adapters
└── Hosting         # Composition root — DI wiring, configuration, app startup extensions
```

### Domain
The innermost layer. No dependencies on other layers or frameworks. Contains:
- Entities and aggregate roots
- Value objects
- Domain events
- Core domain interfaces (e.g. `IRepository<T>`)

#### EventStore (`Domain/Events`)

An in-process, priority-ordered event queue. Events implementing `IEvent` are enqueued via `EventStore.EnqueueEvent<T>()` with an optional `EventStoreOrderPriority` (`HIGH`, `DEFAULT`, `LAST`). Dequeuing via `IDomainEventStoreConsumer.TryDequeueEvent()` always drains higher-priority queues first, with FIFO order preserved within the same priority.

```csharp
// producer — call directly on EventStore
store.EnqueueEvent(new OrderPlaced(orderId), EventStoreOrderPriority.HIGH);

// consumer — inject IDomainEventStoreConsumer
while (consumer.TryDequeueEvent(out var evt))
    await dispatch(evt);
```

`EventStore` is the single concrete class; it implements `IDomainEventStoreConsumer` and exposes `EnqueueEvent` directly (no producer interface).

#### Entities (`Domain/Entities`)

Contracts and types shared across all domain entities.

**Identity contracts** — primitive types so EF Core hydration is never affected by guard validation changes:

| Interface | Property | Type |
|---|---|---|
| `IHasId` | `Id` | `int` |
| `IHasGlobalId` | `GlobalId` | `Guid` |
| `IHasUniqueCode` | `UniqueCode` | `string` |
| `IHasAudit` | `Audit` | `Audit` |

**`Audit`** — tracks the full lifecycle of an entity. Defaults: `IsDeleted = false`, strings empty, dates `DateTime.MinValue`.

```csharp
entity.Audit.Created("alice", DateTime.UtcNow);   // sets CreatedBy/At and ModifiedBy/At
entity.Audit.Modified("bob", DateTime.UtcNow);    // updates ModifiedBy/At only
entity.Audit.Deleted("bob", DateTime.UtcNow);     // sets IsDeleted = true, updates ModifiedBy/At
```

`IsDeleted` is never reset by subsequent `Modified` calls.

#### Aggregates (`Domain/Aggregates`)

`AggregateRoot` is the base class for all aggregate roots. It provides a `GlobalId` (new `Guid` by default) and an internal domain event queue exposed via `IDomainEventStoreConsumer`.

```csharp
public class Order : AggregateRoot
{
    public void Place(string customerId)
    {
        // ... domain logic ...
        RaiseDomainEvent(new OrderPlaced(GlobalId, customerId));
    }
}
```

Events raised via `RaiseDomainEvent` are held in the aggregate until drained by the infrastructure layer via `TryDequeueEvent`. Order is FIFO.

### Application
Orchestrates use cases by coordinating domain objects and calling infrastructure interfaces.

#### Registration

Call `AddApplication` during service registration, passing an optional builder to register handler assemblies:

```csharp
services.AddApplication(o =>
{
    o.AddHandlersFromAssembly<MyHandler>();  // by type
    o.AddHandlersFromAssembly(assembly);     // by Assembly
});
```

Guard-registered — calling `AddApplication` more than once throws `ConfigurationException`.

Registered services:
- `IApplication` — entry point for processing requests
- `IApplicationExecutionFactory` — internal factory that resolves handler executions

#### Request types

| Interface | Marker | Description |
|---|---|---|
| `ICommand` | — | Void command (no return value) |
| `IQuery<TResult>` | `TResult : IQueryResult` | Query returning a typed result |
| `INotification` | — | Void notification (fire-and-forget style) |

#### Handlers

| Interface | Constraint | Description |
|---|---|---|
| `ICommandHandler<TCommand>` | `TCommand : ICommand` | Handles a void command |
| `IQueryHandler<TQuery, TResult>` | `TQuery : IQuery<TResult>` | Handles a query |
| `INotificationHandler<TNotification>` | `TNotification : INotification` | Handles a notification |

#### Authorization & Validation

Implement per-request authorization or validation by registering against their respective interfaces. All implementations in the scanned assemblies are resolved automatically.

| Interface | Return type | Throws on failure |
|---|---|---|
| `IRequestAuthorization<TRequest>` | `IExecutionResultWithFailures<string>` | `PolicyAccessDeniedException` |
| `IRequestValidator<TRequest>` | `IExecutionResultWithFailures<string>` | `InvalidRequestException` |

Typed variants (`ICommandAuthorization<T>`, `IQueryValidator<T>`, etc.) are provided for each request type.

#### Processing a request

```csharp
// query with result
var result = await _application.ProcessAsync<MyQuery, MyQueryResult>(query, ct);

// command (void)
await _application.ProcessAsync(command, ct);

// dynamic dispatch by type name and binary payload
await _application.ProcessAsync(requestTypeName, binaryData, ct);
```

### Infrastructure
Implements the interfaces defined in Application and Domain. Contains:
- Persistence (EF Core, Dapper, etc.)
- External service adapters
- Messaging (event publishing, subscriptions)
- Infrastructure-specific configuration

### Hosting
The outermost layer and composition root. Contains:
- `IServiceCollection` extension methods for bootstrapping
- Configuration binding and validation
- Middleware registration
- App startup helpers

#### Application context (`Application/Context`)

Before the application processes a request, the hosting layer must build an `ApplicationContext` — an immutable value object carrying identity, execution metadata, and whether the transaction should be suppressed. This is done via `IApplicationContextBuilder`:

```csharp
var context = contextBuilder.Build(new ApplicationContextBuilderRequest
{
    SuppressTransaction = false,
    ConfigureIdentity = ip => ip.Authenticate(claimsPrincipal),
    ConfigureMetadata = mp => mp.Initialize(metadataRequest),
    IsExecutionRequired = true,
});
```

`Build` may only be called once per scope. Calling it a second time throws `InternalServiceException`. `ApplicationContext` is `internal` — the only way to produce one is through `IApplicationContextBuilder`, ensuring identity and metadata are always configured before `ProcessAsync` is called. `ApplicationContext` is then passed explicitly to each `ProcessAsync` call:

```csharp
var result = await application.ProcessAsync(request, context, cancellationToken);
```

`ApplicationContext.SuppressTransaction` is read by `Application` to decide whether to open a database transaction for the current request.

`Build` also pushes the following properties into the Serilog log context for the duration of the request:

| Property | Source |
|---|---|
| `RequestId` | `IExecutionMetadata.RequestId` |
| `CorrelationId` | `IExecutionMetadata.CorrelationId` |
| `CausationId` | `IExecutionMetadata.CausationId` |
| `IdentityGlobalId` | `IIdentity.GlobalId` |
| `RequestType` | `IExecutionMetadata.RequestType` |
| `Protocol` | `IExecutionMetadata.Protocol` |

#### Endpoints (`Hosting/Endpoints`)

The Endpoints subsystem maps HTTP routes to application requests using minimal APIs.

**Registration**

```csharp
// During service registration (IServiceCollection)
services.AddEndpoints(optionsConsumer);   // scans hosting assemblies for IEndpointGroup / IEndpoint

// During app startup (WebApplication)
app.RegisterEndpoints(optionsConsumer);   // maps all registered endpoints onto the route table
```

Configure which assemblies to scan via `HostingRegistration.Options`:

```csharp
consumer.Add<HostingRegistration.Options>(o => o.AddHostingAssembly<MyEndpointGroup>());
```

Internal routing (service-to-service POST route at `/internal/{path}`) is enabled by default. Disable via `EndpointsOptions`:

```csharp
consumer.Add<EndpointsOptions>(o => o.DisableInternalRouting());
```

**`EndpointApplicationContextBuilder`**

`IEndpointApplicationContextBuilder` is registered as a singleton by `AddEndpoints` and is the HTTP-specific implementation of `IApplicationContextBuilder`. Its `Build<TRequest>` method:

1. Authenticates the current user against `IIdentityProvider` (if `HttpContext.User.Identity.IsAuthenticated`), or calls `AuthenticateAnonymous()` otherwise
2. Extracts well-known correlation/request/causation IDs from request headers via `IHttpWellKnownHeaders`
3. Filters protected headers (via `IHttpWellKnownProtectedHeaders`) before passing the remainder into `ExecutionMetadataInitializationRequest.Metadata`
4. Initialises `IExecutionMetadataProvider` with the extracted values
5. Returns an `ApplicationContext` passed directly into `ProcessAsync`

Register via `AddHttpWellKnownHeadersDefaultsIfNotRegistered()` (or supply a custom implementation) before calling `AddEndpoints`.

#### Worker services (`Hosting/WorkerServices`)

For background processing, subclass `WorkerService` (a `BackgroundService` base) and provide an `IWorkerServiceScheduler` and an `IApplicationWorker`:

```csharp
public class MyWorker : WorkerService
{
    public MyWorker(IApplicationWorker worker, ILogger<MyWorker> logger)
        : base(worker, logger) { }

    protected override IWorkerServiceScheduler Scheduler { get; }
        = new FibonacciBackoffWorkerServiceScheduler(TimeSpan.FromSeconds(30));

    protected override Task ExecuteTaskAsync(CancellationToken cancellationToken)
        => ApplicationWorker.ProcessAsync(
            new MyCommand(),
            new ApplicationWorkerContext
            {
                Protocol = "worker",
                RequestType = nameof(MyCommand),
                UseSystemIdentity = true,
            },
            cancellationToken);
}
```

`ExecuteTaskTimeout` (default 55 s) cancels the task if it runs too long. Set to `null` to disable.

**`IApplicationWorker`**

Registered as a singleton by `AddApplication`. Creates a child `IServiceScope` per call, builds the `ApplicationContext` via `IApplicationContextBuilder`, then dispatches the request. Three overloads:

```csharp
// Typed request with result
Task<TResponse> ProcessAsync<TRequest, TResponse>(
    TRequest request,
    Func<IApplicationContextBuilder, ApplicationContext> buildContext,
    CancellationToken cancellationToken);

// Typed void request
Task<EmptyResult> ProcessAsync<TRequest>(
    TRequest request,
    Func<IApplicationContextBuilder, ApplicationContext> buildContext,
    CancellationToken cancellationToken);

// Dynamic dispatch by type name and binary payload (e.g. from messaging)
Task<EmptyResult> ProcessAsync(
    string requestType,
    BinaryData payload,
    Func<IApplicationContextBuilder, ApplicationContext> buildContext,
    CancellationToken cancellationToken);
```

`ApplicationWorkerExtensions` provides convenience overloads that accept an `ApplicationWorkerContext` instead of a raw builder delegate:

```csharp
await worker.ProcessAsync(
    new MyCommand(),
    new ApplicationWorkerContext
    {
        Protocol = "worker",
        RequestType = nameof(MyCommand),
        UseSystemIdentity = true,
        SuppressTransaction = false,
    },
    cancellationToken);
```

`ApplicationWorkerContext` defaults `RequestId` and `CorrelationId` to new GUIDs — construct a new instance per call to get unique IDs.

**`IsExecutionRequired`**

`ApplicationWorkerContext.IsExecutionRequired` (default `true`) controls what happens when no handler is registered for the dispatched request type:

| Value | Behaviour |
|---|---|
| `true` | `NotFoundException` thrown — handler is mandatory |
| `false` | Falls back to `RequestEmptyExecution` — silent success (no-op) |

Set `IsExecutionRequired = false` for messaging consumers that may receive event types they do not yet handle.

**`FibonacciBackoffWorkerServiceScheduler`**

Implements `IWorkerServiceScheduler` with Fibonacci backoff on errors:

| Method | Behaviour |
|--------|-----------|
| `DelayOnSuccess` | Resets Fibonacci state; delays by `successDelay` |
| `DelayOnError` | Delays by `min(baseErrorDelay × fibB, maxErrorDelay)`; advances sequence |

Fibonacci multiplier sequence: 1, 1, 2, 3, 5, 8, 13, …

```csharp
// Defaults: baseErrorDelay = successDelay, maxErrorDelay = 1 hour
new FibonacciBackoffWorkerServiceScheduler(TimeSpan.FromSeconds(30));

// Full control:
new FibonacciBackoffWorkerServiceScheduler(
    successDelay:   TimeSpan.FromSeconds(30),
    baseErrorDelay: TimeSpan.FromSeconds(30),
    maxErrorDelay:  TimeSpan.FromHours(1));
```

Both `successDelay` and `baseErrorDelay` must be ≥ 1 s. `maxErrorDelay` must be ≥ `baseErrorDelay`.

#### Messaging (`Hosting/Messaging`)

`AzureServiceBusProcessorMessageHandler` implements `IAzureServiceBusProcessorMessageHandler` and is the bridge between Azure Service Bus processor callbacks and `IApplicationWorker`.

On each message received it:
1. Reads `Subject` as the request type
2. Passes `BinaryData` body as the payload
3. Dispatches via `IApplicationWorker.ProcessAsync(requestType, payload, buildContext, ct)`
4. Sets `IsExecutionRequired = false` — messages for unregistered types complete silently
5. Sets `UseSystemIdentity = true` and `Protocol = "amqp-asb"`
6. Reads `CausationId` from `ApplicationProperties`

Registered as a singleton by `KernelModule` (auto-wired). Inject `IAzureServiceBusProcessorMessageHandler` into an `IAzureServiceBusProcessor` subscription to connect it.

**Defining an endpoint group**

Implement `IEndpointGroup` (or subclass `EndpointGroup`) and call the extension methods:

```csharp
public class OrderEndpoints : EndpointGroup
{
    public OrderEndpoints() : base("orders")
    {
        this.AddCommandEndpoint<PlaceOrderRequest>();
        this.AddQueryEndpoint<GetOrderRequest, GetOrderResponse>();
        this.AddCommandEndpoint<CancelOrderRequest>("cancel");  // overrideAction
    }
}
```

**Extension methods**

| Method | HTTP | Binding | `SuppressTransaction` |
|--------|------|---------|----------------------|
| `AddCommandEndpoint<TCommand>()` | POST | FromBody | `false` (transaction active) |
| `AddQueryEndpoint<TQuery, TResult>()` | GET | AsParameters | `true` (no transaction) |
| `AddEndpoint<T>(method, bindingType, execution)` | custom | custom | — (caller sets `SuppressTransaction` on `IEndpointExecution<T>`) |

**Authorization**

The group default is `EndpointAuthorizationRequireAuthenticatedUser`. Override per-endpoint or for the whole group:

| Builder | Behaviour |
|---------|-----------|
| `EndpointAuthorizationAllowAnonymous` | `.AllowAnonymous()` |
| `EndpointAuthorizationRequireAuthenticatedUser` | `.RequireAuthorization(cfg => cfg.RequireAuthenticatedUser())` |
| `EndpointAuthorizationRequireRoles(string[])` | `.RequireAuthorization(cfg => cfg.RequireRole(...))` |
| `EndpointAuthorizationRequirePolicies(string[])` | `.RequireAuthorization(policies)` |
| `EndpointAuthorizationRequirePolicy(AuthorizationPolicy)` | `.RequireAuthorization(policy)` |

**Failure response**

All exceptions are caught by `EndpointExecution` and returned as a JSON body with the appropriate HTTP status code:

```json
{
  "code": "ORDER_NOT_FOUND",
  "message": "ORDER_NOT_FOUND",
  "parameters": { "Identifier": ["42"] }
}
```

| Exception | HTTP |
|-----------|------|
| `InvalidRequestException` | 400 |
| `AccessDeniedException` (and subtypes) | 403 |
| `NotFoundException` (and `NotFoundException<T>`) | 404 |
| `ServiceException` (other domain) | 500 |
| Unexpected exception | 500 — `code` is `exception.GetType().Name` |

**`NotFoundException`**

```csharp
throw new NotFoundException<Order>(orderId);           // ORDER_NOT_FOUND, Identifier = "{orderId}"
throw new NotFoundException("Order", orderId);         // same, by string resource name
throw new NotFoundException("custom message");         // freeform message
```

## Design Principles

- Dependency rule is strictly enforced: inner layers have no knowledge of outer layers
- `Domain` and `Application` reference no NuGet infrastructure packages
- `Hosting` is the only layer that wires everything together via DI
- Designed to be extended by concrete client apps, not modified

## Components

`Comharte.Kernel.Components` is the companion utility library. It provides opt-in, cross-cutting infrastructure building blocks consumed by both Kernel-based apps and standalone services. It is a leaf dependency — it has no knowledge of Kernel.

See [`Comharte.Kernel.Components.md`](Comharte.Kernel.Components.md) for the full component catalogue.

| Component | Registration | Description |
|---|---|---|
| `Logger` | `AddKernelLogger()` | Structured logging via Serilog with Application Insights and correlation context |
| `Identity` | `AddIdentity()` | Current user identity (`IIdentity`) from claims |
| `ExecutionMetadata` | `AddExecution()` | Per-request correlation, causation and request IDs |
| `Http.Clients` | `AddHttpClients()` | Resilient typed HTTP clients with retry and circuit-breaker |
| `Repository` | `AddRepository()` | EF Core repository, entity tracker, event outbox, storage gateway |
| `Cache` | `AddInMemoryCache()` / `AddDistributedCache()` | In-memory and distributed (Redis / fallback) caching |
| `Azure.Identity` | `AddAzureIdentity()` | Azure credential provider from config (WorkloadIdentity, ClientSecret, Certificate) |
| `Azure.KeyVault` | `AddAzureKeyVaultConfiguration()` | Azure Key Vault as an `IConfiguration` source |
| `Azure.AppConfiguration` | `AddAzureAppConfiguration()` | Azure App Configuration as an `IConfiguration` source |
| `Azure.ServiceBus` | `AddAzureServiceBus()` | Azure Service Bus senders and processors |
| `Azure.ComponentCachedFactory` | (abstract base) | Lock-guarded in-memory factory cache for Azure SDK clients |
