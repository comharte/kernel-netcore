# Comharte.Kernel.Components — Azure.ServiceBus

Registers Azure Service Bus senders and processors as DI services. Supports multiple queues/topics with shared or independent Service Bus namespaces, processor suspension on critical errors, and queue vs. topic/subscription routing controlled by configuration.

## Registration

Call `AddAzureServiceBus` on `IServiceCollection` during host setup. `IConfiguration` must be passed explicitly:

```csharp
builder.Services.AddAzureServiceBus(builder.Configuration);
```

After the host is built, call `RunAzureServiceBus` to start all configured processors:

```csharp
await app.RunAzureServiceBus();
```

`RunAzureServiceBus` obtains all Service Bus clients, warms up all senders, and starts `StartProcessingAsync` on each processor. It is guarded against double-initialisation.

If the `AzureServiceBus` section is absent, `AddAzureServiceBus` is a no-op — the component is fully opt-in. If the section is present but invalid, `ConfigurationException` is thrown.

`AddAzureServiceBus` requires the `AzureIdentity` section — it calls `CreateAzureIdentityProvider()` internally and uses the `Default` identity's credentials for all Service Bus connections.

The caller must register `IAzureServiceBusProcessorMessageHandler` before calling `AddAzureServiceBus` if processors are configured. The DI container will fail at resolution time if this dependency is absent.

## Configuration

```json
{
  "AzureIdentity": {
    "Default": {
      "AuthType": "WorkloadIdentity",
      "TenantId": "00000000-0000-0000-0000-000000000000",
      "ClientId": "00000000-0000-0000-0000-000000000001"
    }
  },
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
      },
      "commands": {
        "HostName": "mybus.servicebus.windows.net",
        "EntityPath": "commands-queue"
      }
    }
  }
}
```

### AzureServiceBusConfiguration

| Field | Type | Description |
|---|---|---|
| `Senders` | `Dictionary<string, EntityModel>` | Named sender definitions |
| `Processors` | `Dictionary<string, EntityModel>` | Named processor definitions |

### EntityModel

| Field | Type | Description |
|---|---|---|
| `HostName` | `string` | Fully qualified Service Bus namespace (required) |
| `EntityPath` | `string` | Queue or topic name (required) |
| `SubscriptionName` | `string` | Subscription name for topic processors; empty for queue processors |

Validation rules:
- All sender keys must be non-empty — `SENDER_KEY_EMPTY`
- All processor keys must be non-empty — `PROCESSOR_KEY_EMPTY`
- All sender `HostName` values must be non-empty — `SENDER_EMPTY_HOST`
- All sender `EntityPath` values must be non-empty — `SENDER_EMPTY_ENTITY_PATH`
- All processor `HostName` values must be non-empty — `PROCESSOR_EMPTY_HOST`
- All processor `EntityPath` values must be non-empty — `PROCESSOR_EMPTY_ENTITY_PATH`
- Senders must not have a `SubscriptionName` (subscriptions are for topic consumers only) — `SENDER_INVALID_SUBSCRIPTION`

## Sending messages

Inject `IAzureServiceBusSenderFactory` and call `CreateSender(key)` where `key` matches a name in `Senders`:

```csharp
public class OrderService(IAzureServiceBusSenderFactory senderFactory)
{
    public async Task PublishAsync(Order order, CancellationToken ct)
    {
        var sender = senderFactory.CreateSender("orders");
        var message = new ServiceBusMessage(BinaryData.FromObjectAsJson(order));
        await sender.SendMessageAsync(message, ct);
    }
}
```

Senders are cached by key and automatically recreated if the underlying connection is closed.

## Processing messages

Implement `IAzureServiceBusProcessorMessageHandler` and register it before calling `AddAzureServiceBus`:

```csharp
public class EventMessageHandler : IAzureServiceBusProcessorMessageHandler
{
    public async Task Handle(ProcessMessageEventArgs args)
    {
        var payload = args.Message.Body.ToObjectFromJson<MyEvent>();
        // process...
        await args.CompleteMessageAsync(args.Message);
    }
}

// In host setup:
builder.Services.AddSingleton<IAzureServiceBusProcessorMessageHandler, EventMessageHandler>();
builder.Services.AddAzureServiceBus(builder.Configuration);
```

All processors share the same message handler. Routing to the correct processor is determined by `EntityPath` and `SubscriptionName` configured per processor key.

## Error handling and processor suspension

`AzureServiceBusProcessorErrorHandler` handles processor errors. Critical exceptions trigger automatic processor suspension for 3 minutes, after which processing resumes. Non-critical exceptions are logged as errors without suspension.

Critical exceptions:
- `TimeoutException`
- `WebSocketException`
- `UnauthorizedAccessException`
- `ServiceBusException` with reason `MessagingEntityNotFound`, `MessagingEntityDisabled`, or `ServiceCommunicationProblem`

Suspension runs as a fire-and-forget background task, deduplicated per processor — a second critical error while suspension is in progress is ignored.

## Service registrations

`AddAzureServiceBus` registers the following singletons:

| Service | Implementation |
|---|---|
| `IComponentCachedFactory<AzureServiceBusClient, string>` | `AzureServiceBusClientFactory` |
| `IAzureServiceBusSenderFactory` | `AzureServiceBusSenderFactory` |
| `IComponentCachedFactory<AzureServiceBusSender, string>` | `AzureServiceBusSenderFactory` |
| `IAzureServiceBusProcessorErrorHandler` | `AzureServiceBusProcessorErrorHandler` |
| `IComponentCachedFactory<AzureServiceBusProcessor, string>` | `AzureServiceBusProcessorFactory` |
| `AzureServiceBusInitializer` | `AzureServiceBusInitializer` |
