# Comharte.Kernel — Events

## Overview

The Kernel provides two event stores, each targeting a different layer:

| Store | Layer | Enqueue API | Consumer visibility |
|---|---|---|---|
| `DomainEventStore` | Domain | `EnqueueEvent<TEvent>(evt, OrderPriority)` | public `TryDequeue` |
| `ApplicationEventStore` | Application | `Enqueue<TEvent>(evt, int priority)` | internal `TryDequeue` |

Both inherit `EventStoreBase` (Components) and share the same priority-ordered, FIFO-within-priority queue mechanism.

---

## Priority

Priorities are plain `int` values. `EventStoreBase` exposes three constants:

```csharp
EventStoreBase.PriorityHigh    // 10
EventStoreBase.PriorityDefault // 100  ← default
EventStoreBase.PriorityLast    // 1000
```

Lower value = dequeued first. Any integer can be used — callers are not restricted to these three.

---

## DomainEventStore

Lives on `AggregateRoot`. Enqueue is restricted to `IEvent` and uses the `OrderPriority` enum:

```csharp
public enum OrderPriority
{
    HIGH    = EventStoreBase.PriorityHigh,
    DEFAULT = EventStoreBase.PriorityDefault,
    LAST    = EventStoreBase.PriorityLast,
}
```

Aggregate roots raise events via `RaiseDomainEvent`:

```csharp
public class OrderAggregate : AggregateRoot
{
    public void Place()
    {
        // ... domain logic ...
        RaiseDomainEvent(new OrderPlaced(GlobalId));
    }
}
```

`RaiseDomainEvent` always enqueues at `OrderPriority.DEFAULT`. To control priority, call `DomainEvents.EnqueueEvent` directly:

```csharp
DomainEvents.EnqueueEvent(new OrderPlaced(GlobalId), OrderPriority.HIGH);
```

The orchestration layer drains domain events via `IEventStoreConsumer.TryDequeue` — the aggregate root exposes this through `IDomainEventStoreConsumer`.

---

## ApplicationEventStore

Intended for application-layer handlers that need to raise events outside of an aggregate root — for example, events derived from multiple aggregates or cross-cutting application events.

Enqueue is restricted to `IEvent` via `IApplicationEventStoreProducer`:

```csharp
public interface IApplicationEventStoreProducer
{
    void Enqueue<TEvent>(TEvent eventData, int priority = EventStoreBase.PriorityDefault)
        where TEvent : class, IEvent;
}
```

### How to enqueue from a handler

Inject `IApplicationEventStoreProducer` into your handler:

```csharp
public class PlaceOrderHandler : ICommandHandler<PlaceOrderCommand>
{
    private readonly IApplicationEventStoreProducer _events;

    public PlaceOrderHandler(IApplicationEventStoreProducer events)
    {
        _events = events;
    }

    public Task HandleAsync(PlaceOrderCommand command, CancellationToken cancellationToken)
    {
        // ... handler logic ...
        _events.Enqueue(new OrderPlaced(command.OrderId));
        return Task.CompletedTask;
    }
}
```

To raise at a specific priority:

```csharp
_events.Enqueue(new OrderPlaced(command.OrderId), EventStoreBase.PriorityHigh);
```

### Consumer

`IApplicationEventStoreConsumer` is `internal` — only the Kernel's orchestration pipeline consumes application events. Client code does not drain the store directly.

---

## Inheritance hierarchy

```
EventStoreBase  (Components — protected Enqueue/TryDequeue)
├── EventStore              (Components — generic, no IEvent restriction)
├── DomainEventStore        (Kernel Domain — EnqueueEvent(IEvent, OrderPriority))
└── ApplicationEventStore   (Kernel Application — Enqueue(IEvent, int priority))
```
