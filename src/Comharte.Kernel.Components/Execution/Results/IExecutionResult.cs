namespace Comharte.Kernel.Components.Execution.Results;

public interface IExecutionResult
{
    public bool IsFailure { get; }
}

public interface IExecutionResultWithFailures<TFailure> : IExecutionResult, IReadOnlyCollection<TFailure>;

public interface IExecutionResultWithValue<TValue> : IExecutionResult
{
    public TValue? Value { get; }
}

public interface IExecutionResult<TFailure, TValue> : IExecutionResultWithFailures<TFailure>, IExecutionResultWithValue<TValue>;
