# Comharte.Kernel.Components.Time

Testable UTC time abstraction over .NET's `TimeProvider`.

## Registration

```csharp
services.AddTime();

// Custom TimeProvider (e.g. for testing)
services.AddTime(o => o.TimeProvider = fakeTimeProvider);
```

Defaults to `TimeProvider.System`. The `Options.TimeProvider` property accepts any `TimeProvider` subclass.

## ITimeService

```csharp
public interface ITimeService
{
    DateTime SystemDate();

    DateTimeOffset SystemDateOffset();
}
```

| Method | Return type | Notes |
|---|---|---|
| `SystemDate()` | `DateTime` | UTC, `DateTimeKind.Utc` |
| `SystemDateOffset()` | `DateTimeOffset` | UTC, offset = `TimeSpan.Zero` |

Both methods delegate to `TimeProvider`, so time can be controlled in tests by supplying a `FakeTimeProvider`.

## TimeProviderExtensions

`SystemDate()` and `SystemDateOffset()` are also available as extension methods directly on `TimeProvider`:

```csharp
TimeProvider.System.SystemDate();       // DateTime, DateTimeKind.Utc
TimeProvider.System.SystemDateOffset(); // DateTimeOffset
```

`SystemDate()` uses `.UtcDateTime` (not `.DateTime`) to preserve `DateTimeKind.Utc`.

## Testing

Use `Microsoft.Extensions.TimeProvider.Testing.FakeTimeProvider` to control time in unit tests:

```csharp
var fake = new FakeTimeProvider(new DateTimeOffset(2024, 1, 15, 12, 0, 0, TimeSpan.Zero));
services.AddTime(o => o.TimeProvider = fake);
```

## Service registrations

| Type | Lifetime |
|---|---|
| `ITimeService` | Singleton |
