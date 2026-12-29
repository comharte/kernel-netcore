# Comharte.Kernel.Components — Logger

Serilog-based structured logging with support for console and Azure Application Insights sinks, per-sink dynamic log-level control, and enrichment from configuration.

## Registration

Call `AddLogger` on `IServiceCollection` during app startup. The method is an extension from `Comharte.Kernel.Components.Logger.LoggerRegistration`.

```csharp
services.AddLogger(configuration, options =>
{
    options.ApplicationInsightsCredentials = new DefaultAzureCredential();
}, out var loggerResult);

// loggerResult.DiagnosticLogger — ILogger available before the DI container is built
```

`AddLogger` is guard-registered — calling it more than once throws `ConfigurationException`.

## Configuration

Add a `LoggerConfiguration` section to your `appsettings.json`:

```json
{
  "Logger": {
    "MinimumLevel": {
      "Global": "Information",
      "Override": {
        "Microsoft": "Warning",
        "Microsoft-EntityFrameworkCore": "Warning"
      }
    },
    "Enrich": {
      "Properties": {
        "Application": "MyService",
        "Environment": "Production"
      }
    },
    "Sinks": {
      "Console": {
        "Enabled": true,
        "MinimumLevel": "Debug"
      },
      "ApplicationInsights": {
        "Enabled": true,
        "MinimumLevel": "Information",
        "InstrumentationKey": "<your-key>"
      }
    }
  }
}
```

### MinimumLevel

| Field | Type | Description |
|---|---|---|
| `Global` | `LogEventLevel` | Default minimum level for all loggers |
| `Override` | `Dictionary<string, LogEventLevel>` | Per-namespace overrides; dashes in keys are normalised to dots |

### Sinks

Both sinks are opt-in via `Enabled`. When disabled, the sink is not registered at all.

| Field | Type | Description |
|---|---|---|
| `Enabled` | `bool` | Activates the sink |
| `MinimumLevel` | `LogEventLevel?` | Sink-specific override; falls back to global if omitted |

**ApplicationInsights** additionally requires:
- `InstrumentationKey` — non-empty string
- `options.ApplicationInsightsCredentials` — a `TokenCredential` (e.g. `DefaultAzureCredential`) passed via `AddLogger` options

## Context Properties

Use `LoggerContext.AddProperty` to push ad-hoc properties onto the log context for a scoped operation:

```csharp
using var scope = LoggerContext.AddProperty("CorrelationId", correlationId);
// all log entries within this scope carry CorrelationId
```

## Dynamic Log Levels

`LoggerLevelController` (internal) manages per-sink `LoggingLevelSwitch` instances. Each sink gets its own switch keyed by sink name, allowing log levels to be changed at runtime without restart.
