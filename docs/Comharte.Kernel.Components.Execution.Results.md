# Comharte.Kernel.Components — Execution Results

Typed result objects for representing success or failure of an operation, with optional typed failure details.

## Interfaces

| Interface | Extends | Description |
|---|---|---|
| `IExecutionResult` | — | Base result: exposes `IsFailure` |
| `IExecutionResult<TResult>` | `IExecutionResult` | Adds nullable `Result` |
| `IExecutionResult<TResult, TFailure>` | `IExecutionResult<TResult>`, `IReadOnlyCollection<TFailure>` | Adds a collection of typed failures |

## ExecutionResult

Non-generic result for operations that produce no value.

```csharp
var ok  = ExecutionResult.Success();
var err = ExecutionResult.Failure();
```

## ExecutionResult\<TResult\>

Result for operations that produce a value. `Result` is `null` on failure.

```csharp
var ok  = ExecutionResult<Order>.Success(order);
var err = ExecutionResult<Order>.Failure();

if (!ok.IsFailure)
    Process(ok.Result);
```

`IsFailure` is driven by the explicit flag passed at construction — always check `IsFailure` before accessing `Result`.

## ExecutionResult\<TResult, TFailure\>

Result for operations that accumulate typed failures (e.g. validation errors). `IsFailure` is `true` when the failures collection is non-empty.

```csharp
// success
var ok = ExecutionResult<Order, ValidationError>.Success(order);

// failure with params
var err = ExecutionResult<Order, ValidationError>.Failure(
    new ValidationError("Name is required"),
    new ValidationError("Email is invalid"));

// combine two failure collections
var combined = ExecutionResult<Order, ValidationError>.Combine(errors, new ValidationError("Extra"));

// combine with a result
var combined = ExecutionResult<Order, ValidationError>.Combine(order, errors, new ValidationError("Extra"));
```

The result implements `IReadOnlyCollection<TFailure>` — enumerate directly to iterate failures:

```csharp
foreach (var failure in result)
    logger.LogWarning(failure.Message);
```

## Factory summary

| Method | Class | IsFailure | Result | Failures |
|---|---|---|---|---|
| `Success()` | `ExecutionResult` | `false` | — | — |
| `Failure()` | `ExecutionResult` | `true` | — | — |
| `Success(value)` | `ExecutionResult<T>` | `false` | `value` | — |
| `Failure()` | `ExecutionResult<T>` | `true` | `null` | — |
| `Success(value)` | `ExecutionResult<T, F>` | `false` | `value` | empty |
| `Failure(params)` | `ExecutionResult<T, F>` | `true` if any | `null` | provided failures |
| `Combine(result, first, params)` | `ExecutionResult<T, F>` | `true` if any | `result` | merged |
| `Combine(first, params)` | `ExecutionResult<T, F>` | `true` if any | `null` | merged |
