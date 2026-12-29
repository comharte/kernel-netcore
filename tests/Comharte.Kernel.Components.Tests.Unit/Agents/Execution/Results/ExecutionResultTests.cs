namespace Comharte.Kernel.Components.Tests.Unit.Agents.Execution.Results;

public class ExecutionResultTests
{
    [Fact]
    public void Success_IsFailureFalse()
    {
        var result = ExecutionResult.Success();

        Assert.False(result.IsFailure);
    }

    [Fact]
    public void Failure_IsFailureTrue()
    {
        var result = ExecutionResult.Failure();

        Assert.True(result.IsFailure);
    }
}

public class ExecutionResultWithFailuresTests
{
    [Fact]
    public void Success_IsFailureFalse_CountZero()
    {
        var result = ExecutionResultWithFailures<string>.Success();

        Assert.False(result.IsFailure);
        Assert.Empty(result);
    }

    [Fact]
    public void Failure_WithFailures_IsFailureTrue_ContainsAll()
    {
        var result = ExecutionResultWithFailures<string>.Failure("err1", "err2");

        Assert.True(result.IsFailure);
        Assert.Equal(2, result.Count);
        Assert.Contains("err1", result);
        Assert.Contains("err2", result);
    }

    [Fact]
    public void Failure_NoFailures_IsFailureFalse()
    {
        var result = ExecutionResultWithFailures<string>.Failure();

        Assert.False(result.IsFailure);
    }

    [Fact]
    public void Enumeration_YieldsAllFailures()
    {
        var result = ExecutionResultWithFailures<string>.Failure("a", "b", "c");

        Assert.Equal(["a", "b", "c"], result.ToList());
    }

    [Fact]
    public void ImplementsIExecutionResultWithFailures()
    {
        IExecutionResultWithFailures<string> result = ExecutionResultWithFailures<string>.Failure("err");

        Assert.True(result.IsFailure);
        Assert.Single(result);
    }
}

public class ExecutionResultWithValueTests
{
    [Fact]
    public void Success_IsFailureFalse_ValueSet()
    {
        var result = ExecutionResultWithValue<string>.Success("value");

        Assert.False(result.IsFailure);
        Assert.Equal("value", result.Value);
    }

    [Fact]
    public void Failure_IsFailureTrue_ValueNull()
    {
        var result = ExecutionResultWithValue<string>.Failure();

        Assert.True(result.IsFailure);
        Assert.Null(result.Value);
    }

    [Fact]
    public void ImplementsIExecutionResultWithValue()
    {
        IExecutionResultWithValue<string> result = ExecutionResultWithValue<string>.Success("value");

        Assert.False(result.IsFailure);
        Assert.Equal("value", result.Value);
    }
}

public class ExecutionResultCombinedTests
{
    [Fact]
    public void Success_IsFailureFalse_ValueSet_CountZero()
    {
        var result = ExecutionResult<string, string>.Success("value");

        Assert.False(result.IsFailure);
        Assert.Equal("value", result.Value);
        Assert.Empty(result);
    }

    [Fact]
    public void Failure_IsFailureTrue_ValueNull_ContainsFailures()
    {
        var result = ExecutionResult<string, string>.Failure("err1", "err2");

        Assert.True(result.IsFailure);
        Assert.Null(result.Value);
        Assert.Equal(2, result.Count);
        Assert.Contains("err1", result);
        Assert.Contains("err2", result);
    }

    [Fact]
    public void Combine_WithValue_MergesFailures()
    {
        var first = new List<string> { "err1", "err2" };

        var result = ExecutionResult<string, string>.Combine("value", first, "err3");

        Assert.True(result.IsFailure);
        Assert.Equal("value", result.Value);
        Assert.Equal(3, result.Count);
    }

    [Fact]
    public void Combine_WithoutValue_ValueIsNull()
    {
        var first = new List<string> { "err1" };

        var result = ExecutionResult<string, string>.Combine(first, "err2");

        Assert.True(result.IsFailure);
        Assert.Null(result.Value);
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void ImplementsIExecutionResult()
    {
        IExecutionResult<string, string> result = ExecutionResult<string, string>.Success("value");

        Assert.False(result.IsFailure);
        Assert.Equal("value", result.Value);
        Assert.Empty(result);
    }
}
