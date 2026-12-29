# Components

Utility component library providing reusable, infrastructure-level building blocks for Kernel services and applications.

```
Comharte.Kernel.Components
├── Azure/
│   ├── AppConfiguration/
│   ├── BlobStorage/
│   ├── Identity/
│   ├── KeyVault/
│   └── ServiceBus/
│       ├── Clients/
│       ├── Processor/
│       └── Senders/
├── Cache/
├── Collections/
├── EventStore/
├── Execution/
├── Http/
│   ├── Clients/
│   └── WellKnownHeaders/
├── Identity/
├── Logger/
├── Options/
├── Reflection/
├── Repository/
│   ├── Database/
│   ├── EntityTracker/
│   ├── Events/
│   └── StorageGateway/
├── Shared/
│   ├── Converters/
│   ├── Exceptions/
│   └── Extensions/
├── Threading/
│   └── Schedulers/
└── Time/
```

---

## Azure.AppConfiguration

- **Description:** Allows reading configuration from App Configuration (Azure)
- **Dependencies:** Components.Azure.Identity
- **Registration:** optional-configuration-based (`AddAzureAppConfiguration`)
- **Configuration:**
  ```json
  {
    "AzureAppConfiguration": {
      "Endpoint": "https://my-store.azconfig.io",
      "Filters": [
        { "Key": "MyApp", "Label": "Production" }
      ]
    }
  }
  ```

## Azure.BlobStorage

- **Description:** Allows uploading, downloading, and deleting blobs in Azure Blob Storage
- **Dependencies:** Components.Azure.Identity
- **Registration:** optional-configuration-based (`AddAzureBlobStorage`)
- **Configuration:**
  ```json
  {
    "AzureBlobStorage": {
      "Containers": {
        "files": {
          "AccountUri": "https://account.blob.core.windows.net",
          "ContainerName": "files"
        }
      }
    }
  }
  ```

## Azure.Identity

- **Description:** Provides Azure credential management supporting multiple named identities and authentication types (WorkloadIdentity, ManagedIdentity, ClientCertificate, Default)
- **Dependencies:** none
- **Registration:** optional-configuration-based (`AddAzureIdentity`)
  - Falls back to a `DefaultAzureCredential` provider when no configuration section is present (`UseDefaultIfConfigurationNotFound = true` by default); `DefaultAzureCredential` iterates through all available authentication methods (environment variables, workload identity, managed identity, Visual Studio, CLI, etc.)
  - `AzureIdentityRegistration.Result` out param indicates whether the default provider was used (`IsDefaultProvider`)
- **Configuration:**
  ```json
  {
    "AzureIdentity": {
      "Default": {
        "AuthType": "WorkloadIdentity",
        "TenantId": "00000000-0000-0000-0000-000000000000",
        "ClientId": "00000000-0000-0000-0000-000000000001"
      }
    }
  }
  ```

## Azure.KeyVault

- **Description:** Allows reading secrets from Azure Key Vault as configuration
- **Dependencies:** Components.Azure.Identity
- **Registration:** optional-configuration-based (`AddAzureKeyVaultConfiguration`)
- **Configuration:**
  ```json
  {
    "AzureKeyVault": {
      "primary": {
        "VaultUri": "https://my-vault.vault.azure.net/",
        "Prefixes": ["MyApp--"]
      }
    }
  }
  ```

## Azure.ServiceBus

- **Description:** Allows sending and receiving messages via Azure Service Bus queues and topics
- **Dependencies:** Components.Azure.Identity
- **Registration:** optional-configuration-based (`AddAzureServiceBus`)
- **Configuration:**
  ```json
  {
    "AzureServiceBus": {
      "Senders": {
        "orders": {
          "HostName": "mybus.servicebus.windows.net",
          "EntityPath": "orders-queue"
        }
      },
      "Processors": {
        "events": {
          "HostName": "mybus.servicebus.windows.net",
          "EntityPath": "events-topic",
          "SubscriptionName": "my-subscription"
        }
      }
    }
  }
  ```

## Cache

- **Description:** Provides in-memory and distributed (Redis) caching abstractions; distributed cache falls back to in-process memory when no configuration is present
- **Dependencies:** none
- **Registration:** optional-configuration-based (`AddDistributedCache`)
  - `CacheRegistration.Options` allows passing `TokenCredential` for passwordless (Managed Identity) Redis authentication
  - Set `UseAzureCacheForRedis: true` to enable Managed Identity authentication against Azure Cache for Redis; `TokenCredential` must be provided via `CacheRegistration.Options` when this flag is set, otherwise a `ConfigurationException` is thrown at registration time
- **Configuration:**
  ```json
  {
    "Cache": {
      "ConnectionString": "myredis.redis.cache.windows.net:6380",
      "UseAzureCacheForRedis": true
    }
  }
  ```

## Collections

- **Description:** Provides an `Enumeration` base type for strongly-typed, discoverable enumerations identified by a stable `Guid` and a string key

## EventStore

- **Description:** Provides an in-process priority queue for buffering domain events within a request scope, decoupling event production from consumption

## Execution

- **Description:** Provides per-request execution metadata (protocol, request type, request ID, correlation ID, causation ID) as a scoped service
- **Registration:** auto (`AddExecution`)

## Http

- **Description:** Provides HTTP routing conventions and route path helpers for service, system, and internal endpoints

## Http.Clients

- **Description:** Provides a named HTTP client factory with per-client configuration, resilience pipelines, and delegating handler support
- **Dependencies:** none
- **Registration:** optional-configuration-based (`AddHttpClients`)
- **Configuration:**
  ```json
  {
    "HttpClients": {
      "payments-api": {
        "BaseAddress": "https://payments.internal/",
        "Scope": "payments",
        "Route": "/api/v1",
        "Timeout": 5000
      }
    }
  }
  ```

## Http.WellKnownHeaders

- **Description:** Provides header name resolution for well-known HTTP headers (correlation ID, request ID, causation ID) and protected header detection, with a default implementation and override support
- **Registration:** auto (`AddHttpWellKnownHeadersDefaultsIfNotRegistered`)

## Identity

- **Description:** Provides a scoped identity model with `ClaimsPrincipal`-based authentication, typed claim lookup, and structured access-denied exceptions
- **Dependencies:** none
- **Registration:** auto (`AddIdentityProvider`)

## Logger

- **Description:** Provides Serilog-based structured logging with console and Azure Application Insights sinks, per-sink dynamic log-level control, and enrichment from configuration
- **Dependencies:** none
- **Registration:** optional-configuration-based (`AddLogger`)
  - Falls back to console-only logging when no configuration section is present
- **Configuration:**
  ```json
  {
    "Logger": {
      "MinimumLevel": {
        "Global": "Information",
        "Override": {
          "Microsoft": "Warning"
        }
      },
      "Enrich": {
        "Properties": {
          "Application": "MyService",
          "Environment": "Production"
        }
      },
      "Sinks": {
        "Console": { "Enabled": true, "MinimumLevel": "Debug" },
        "ApplicationInsights": { "Enabled": true, "MinimumLevel": "Information" }
      }
    }
  }
  ```

## Options

- **Description:** Provides a `LockedOptions` base type for options objects that become immutable after configuration is complete

## Reflection

- **Description:** Provides extension methods for assembly scanning, interface implementation checks, and static member value lookup via reflection

## Repository

- **Description:** Provides an EF Core-backed repository pattern with generic `IRepository<TEntity>`, explicit transaction control via `IStorageGateway`, a transactional event outbox via `IEventOutboxRepository`, and EF change-tracker access via `IEntityTracker`
- **Dependencies:** none
- **Registration:** optional-configuration-based (`AddRepository`)
  - Falls back to an unavailable context implementation when no connection string is present; any database operation will throw `ConfigurationRuntimeException` at use-time
  - `RepositoryRegistration.Result` out param exposes `DatabaseAvailable` so callers can inspect whether the database was configured
  - `IEventOutboxRepository` and `IEventOutboxRepositoryFactory` always register; `EventOutboxMigrationContext` only registers when database is available
  - Call `UseRepository` on the host to run event outbox migrations; no-ops silently when database is unavailable
- **Configuration:**
  ```json
  {
    "ConnectionStrings": {
      "Domain": "Server=.;Database=MyDb;Trusted_Connection=True;"
    }
  }
  ```

## Shared.Converters

- **Description:** Provides `StringConverter` extension methods for typed value conversion from strings (`Guid`, `int`, `long`, `bool`, `DateTime`, `double`, `string`)

## Shared.Exceptions

- **Description:** Provides a `ServiceException` base type with structured message parameters, typed domain exceptions (`ConfigurationException`, `NotFoundException`, `InvalidRequestException`, `InternalServiceException`, `AccessDeniedException`), and a transactional exception marker extension

## Shared.Extensions

- **Description:** Provides `IConfiguration` extensions for section binding with automatic `Configuration`-suffix stripping, and `IServiceCollection` extensions for guard-registration and dependency validation

## Threading

- **Description:** Provides background task management with fire-and-forget and recurring interval workers, Fibonacci back-off on failures, and optional unique-identifier deduplication
- **Dependencies:** none
- **Registration:** auto (`AddThreading`)

## Time

- **Description:** Provides a testable UTC time abstraction over .NET's `TimeProvider`, injectable as `ITimeService`
- **Dependencies:** none
- **Registration:** auto (`AddTime`)
