namespace Comharte.Kernel.Components.Execution.Results;

public class ExecutionResult : IExecutionResult
{
    public static ExecutionResult Success() => new(false);
    public static ExecutionResult Failure() => new(true);

    private readonly bool _isFailure;

    protected ExecutionResult(bool isFailure = false)
    {
        _isFailure = isFailure;
    }

    public virtual bool IsFailure => _isFailure;
}

public class ExecutionResultWithFailures<TFailure> : ExecutionResult, IExecutionResultWithFailures<TFailure>
{
    public new static ExecutionResultWithFailures<TFailure> Success() => new([]);
    public static ExecutionResultWithFailures<TFailure> Failure(params TFailure[] failures) => new([.. failures]);

    private readonly List<TFailure> _failures;

    public int Count => _failures.Count;

    internal ExecutionResultWithFailures(List<TFailure> failures) : base(failures.Count > 0)
    {
        _failures = failures;
    }

    public override bool IsFailure => _failures.Count > 0;

    public IEnumerator<TFailure> GetEnumerator() => _failures.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => _failures.GetEnumerator();
}

public class ExecutionResultWithValue<TValue> : ExecutionResult, IExecutionResultWithValue<TValue>
{
    public static ExecutionResultWithValue<TValue> Success(TValue value) => new(value, false);
    public new static ExecutionResultWithValue<TValue> Failure() => new(default, true);

    private readonly TValue? _value;

    internal ExecutionResultWithValue(TValue? value, bool isFailure) : base(isFailure)
    {
        _value = value;
    }

    public TValue? Value => _value;
}

public class ExecutionResult<TFailure, TValue> : ExecutionResult, IExecutionResult<TFailure, TValue>
{
    public static ExecutionResult<TFailure, TValue> Success(TValue value) => new(value, []);
    public static ExecutionResult<TFailure, TValue> Failure(params TFailure[] failures) => new(default, [.. failures]);

    public static ExecutionResult<TFailure, TValue> Combine(TValue? value, IReadOnlyCollection<TFailure> first, params TFailure[] failures)
        => new(value, [.. first, .. failures]);

    public static ExecutionResult<TFailure, TValue> Combine(IReadOnlyCollection<TFailure> first, params TFailure[] failures)
        => Combine(default, first, failures);

    private readonly List<TFailure> _failures;
    private readonly TValue? _value;

    public int Count => _failures.Count;
    public TValue? Value => _value;

    internal ExecutionResult(TValue? value, List<TFailure> failures) : base(failures.Count > 0)
    {
        _value = value;
        _failures = failures;
    }

    public override bool IsFailure => _failures.Count > 0;

    public IEnumerator<TFailure> GetEnumerator() => _failures.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => _failures.GetEnumerator();
}
