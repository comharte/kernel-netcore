namespace Comharte.Kernel.Components.Tests.Unit.Agents.Shared.Exceptions;

public class AccessDeniedExceptionTests
{
    [Fact]
    public void FormatMessage_UppercasesResourceAndAppendsSuffix()
    {
        var message = ResourceAccessDeniedException.FormatMessage("Order");
        Assert.Equal("ORDER_ACCESS_DENIED", message);
    }

    [Fact]
    public void FormatMessage_AlreadyUppercase_RemainsCorrect()
    {
        var message = ResourceAccessDeniedException.FormatMessage("DOCUMENT");
        Assert.Equal("DOCUMENT_ACCESS_DENIED", message);
    }

    [Fact]
    public void Constructor_Resource_SetsFormattedMessage()
    {
        var ex = new ResourceAccessDeniedException("Invoice");
        Assert.Equal("INVOICE_ACCESS_DENIED", ex.Message);
        Assert.Empty(ex.MessageParameters);
    }

    [Fact]
    public void Constructor_ResourceWithIdentifier_SetsMessageParameters()
    {
        var ex = new ResourceAccessDeniedException("Order", 42);
        Assert.Equal("ORDER_ACCESS_DENIED", ex.Message);
        Assert.True(ex.MessageParameters.ContainsKey("Identifier"));
        Assert.Equal("42", ex.MessageParameters["Identifier"]);
    }

    [Fact]
    public void Constructor_ResourceWithDictionary_SetsMessageParameters()
    {
        var parameters = new Dictionary<string, string> { { "Key", "Value" } };
        var ex = new ResourceAccessDeniedException("Report", parameters);
        Assert.Equal("REPORT_ACCESS_DENIED", ex.Message);
        Assert.Equal("Value", ex.MessageParameters["Key"]);
    }

    [Fact]
    public void Constructor_WithInnerException_ChainsException()
    {
        var inner = new InvalidOperationException("inner");
        var ex = new ResourceAccessDeniedException("Resource", inner);
        Assert.Same(inner, ex.InnerException);
    }

    private class SampleResource { }

    [Fact]
    public void Generic_Constructor_UsesTypeName()
    {
        var ex = new AccessDeniedException<SampleResource>();
        Assert.Equal("SAMPLERESOURCE_ACCESS_DENIED", ex.Message);
    }

    [Fact]
    public void Generic_Constructor_WithDictionary_SetsMessageParameters()
    {
        var parameters = new Dictionary<string, string> { { "X", "Y" } };
        var ex = new AccessDeniedException<SampleResource>(parameters);
        Assert.Equal("SAMPLERESOURCE_ACCESS_DENIED", ex.Message);
        Assert.Equal("Y", ex.MessageParameters["X"]);
    }

    [Fact]
    public void IsServiceException()
    {
        var ex = new ResourceAccessDeniedException("R");
        Assert.IsAssignableFrom<ServiceException>(ex);
    }
}
