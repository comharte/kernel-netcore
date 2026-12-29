# Comharte.Kernel.Components — Repository

EF Core-backed repository pattern with event outbox, entity tracking, and transaction management.

## Registration

Call `AddRepository` on `IServiceCollection` during app startup, then `UseRepository` on `IHost` to run pending migrations before the app starts accepting requests.

```csharp
services.AddRepository(configuration, options =>
{
    options.AddEntityConfigurationAssembly<MyDbEntityTypeConfiguration>();
    options.EnableEventOutboxMigration = true;
    options.RemoveEventOutboxMessageOnSuccess = true;
});

// in startup, before app.Run()
await app.UseRepository();
```

`AddRepository` is guard-registered — calling it more than once throws `ConfigurationException`.

## Configuration

Add a `ConnectionStrings` entry keyed `Domain` to your `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "Domain": "Server=.;Database=MyDb;Trusted_Connection=True;"
  }
}
```

The command timeout defaults to 30 seconds.

## Options

| Property | Type | Default | Description |
|---|---|---|---|
| `EnableEventOutboxMigration` | `bool` | `true` | Runs EF migrations for the event outbox schema on startup |
| `RemoveEventOutboxMessageOnSuccess` | `bool` | `true` | Deletes outbox rows after successful publish; set to `false` to update status instead |
| `AddEntityConfigurationAssembly<T>()` | — | — | Registers assemblies scanned for `IEntityTypeConfiguration<>` implementations |

## IRepository&lt;TEntity&gt;

Generic repository scoped per request. Inject `IRepository<TEntity>` where `TEntity : class`.

```csharp
var items = await _repository.ListAsync(new Query<Order>
{
    Filter = o => o.CustomerId == customerId,
    Page = 1,
    PageSize = 20
}, cancellationToken);

var exists = await _repository.ExistsAsync(new Query<Order>
{
    Filter = o => o.Id == orderId
}, cancellationToken);

var count = await _repository.CountAsync(new Query<Order>
{
    Filter = o => o.Status == OrderStatus.Pending
}, cancellationToken);

_repository.Add(newOrder);
await _repository.SaveChangesAsync(cancellationToken);
```

`Single`, `SingleOrDefault`, `First`, and `FirstOrDefault` are available on the concrete `Repository<TEntity>` and will be exposed as extension methods from the Kernel project.

### Query&lt;TEntity&gt;

| Property | Type | Description |
|---|---|---|
| `Filter` | `Expression<Func<TEntity, bool>>?` | Where predicate |
| `Scope` | `string?` | Named query scope passed to the database context selector |
| `Page` | `int?` | 1-based page number; ignored unless both `Page` and `PageSize` are set |
| `PageSize` | `int?` | Number of rows per page |
| `Sorts` | `Queue<string>?` | Ordered sort directives applied by the database context |
| `TrackEntities` | `bool` | EF change tracking; defaults to `true` |

## IStorageGateway

Explicit transaction control for multi-repository operations. Inject `IStorageGateway`.

```csharp
var transactionKey = await _storageGateway.OpenTransactionAsync(cancellationToken);
try
{
    // repository operations...
    await _storageGateway.CommitTransactionAsync(transactionKey, cancellationToken);
}
catch
{
    await _storageGateway.RollbackTransactionAsync(transactionKey, cancellationToken);
    throw;
}
```

`CommitTransactionAsync` calls `SaveChangesAsync` internally before committing — callers do not need to call it separately when using a transaction.

## IEventOutboxRepository

Manages the transactional event outbox. Inject `IEventOutboxRepository`.

```csharp
_eventOutboxRepository.AddEvents(outboxMessages);
// persisted as part of the ambient SaveChanges / CommitTransaction

await _eventOutboxRepository.MarkAsPublishedAsync(ids, cancellationToken);
await _eventOutboxRepository.MarkAsFailuresAsync(ids, cancellationToken);
await _eventOutboxRepository.SaveFailuresAsync(failures, cancellationToken);
```

Derive domain outbox messages from `EventOutbox`. Status transitions: `Enqueued → Pending → Success | Failure`.

## IEntityTracker

Read EF change-tracker state within the current scope. Inject `IEntityTracker`.

```csharp
var created = _entityTracker.GetCreatedEntities();
var modified = _entityTracker.GetModifiedEntities();
var deleted = _entityTracker.GetDeletedEntities();
var orders = _entityTracker.GetEntities<Order>();
```

Useful in domain event dispatchers or audit interceptors to react to changes before `SaveChanges` is committed.
