# Comharte.Kernel.Components.Threading

Background task management — fire-and-forget and recurring interval workers with structured scheduling and back-off.

## Registration

```csharp
services.AddThreading();
```

Registers `ITaskHandlerFactory` as a singleton. Requires `IHostApplicationLifetime` to be registered (standard in any hosted application).

## ITaskHandlerFactory

The primary entry point. Produces and tracks `ITaskHandler` instances.

```csharp
public interface ITaskHandlerFactory
{
    bool Exists(string uniqueIdentifier);

    ITaskHandler CreateFireAndForget(Func<CancellationToken, Task> action, Action<TaskHandlerFactoryOptions>? optionsBuilder = null);

    ITaskHandler CreateFireAndForgetIfNotExists(Func<CancellationToken, Task> action, Action<TaskHandlerFactoryOptions>? optionsBuilder = null);

    ITaskHandler CreateWorkerInterval(Func<CancellationToken, Task> action, TimeSpan interval, Action<TaskHandlerFactoryOptions>? optionsBuilder = null);
}
```

| Method | Scheduler | Behaviour |
|---|---|---|
| `CreateFireAndForget` | `SchedulerFireAndForget` | Runs the action once and exits |
| `CreateFireAndForgetIfNotExists` | `SchedulerFireAndForget` | Same, but silently returns the existing handler if one with the same identifier is already running |
| `CreateWorkerInterval` | `SchedulerInterval` | Runs the action repeatedly on the given interval with Fibonacci back-off on failures |

## ITaskHandler

Returned by all factory methods.

```csharp
public interface ITaskHandler : IDisposable
{
    string Id { get; }
    void Start();
    void Stop();
}
```

By default (`StartImmediately = true`) the handler starts automatically on creation. Call `Stop()` to cancel and `Dispose()` to release resources.

## TaskHandlerFactoryOptions

Passed via the optional `optionsBuilder` on factory methods.

```csharp
options.UniqueIdentifier = "my-task";   // default: new Guid
options.StartImmediately = false;       // default: true
```

## Schedulers

Schedulers control the execution loop inside each `TaskHandler`.

### SchedulerFireAndForget

Runs the action exactly once. After the first `Delay` or `DelayOnException` call, `ActiveScheduling` becomes `false` and the loop exits.

### SchedulerInterval

Runs the action on a repeating interval with Fibonacci back-off when consecutive exceptions occur.

```csharp
new SchedulerInterval(TimeSpan.FromSeconds(30));
new SchedulerInterval(intervalMs: 5000, exceptionDelayWeight: 500);
```

| Constant | Value | Meaning |
|---|---|---|
| `MIN_INTERVAL_MS` | 100 | Minimum allowed interval |
| `MAX_INTERVAL_MS` | 86 400 000 | Maximum allowed interval (24 h) |
| `MAX_EXCEPTION_DELAY` | 43 200 000 | Cap on extra back-off delay (12 h) |
| `DEFAULT_EXCEPTION_DELAY_WEIGHT` | 1 000 | Multiplier for Fibonacci back-off |

Back-off formula: `extra = min(MAX_EXCEPTION_DELAY, fib(consecutiveFailures) × weight)`. A successful execution resets the failure counter.

## Service registrations

| Type | Lifetime |
|---|---|
| `ITaskHandlerFactory` | Singleton |
