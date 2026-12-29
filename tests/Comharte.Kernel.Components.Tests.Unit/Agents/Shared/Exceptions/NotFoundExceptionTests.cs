namespace Comharte.Kernel.Components.Tests.Unit.Agents.Shared.Exceptions;

public class NotFoundExceptionTests
{
    [Fact]
    public void FormatMessage_UppercasesResourceAndAppendsSuffix()
    {
        var message = NotFoundException.FormatMessage("Order");
        Assert.Equal("ORDER_NOT_FOUND", message);
    }

    [Fact]
    public void FormatMessage_AlreadyUppercase_RemainsCorrect()
    {
        var message = NotFoundException.FormatMessage("INVOICE");
        Assert.Equal("INVOICE_NOT_FOUND", message);
    }

    [Fact]
    public void Constructor_Message_SetsMessage()
    {
        var ex = new NotFoundException("ORDER_NOT_FOUND");
        Assert.Equal("ORDER_NOT_FOUND", ex.Message);
        Assert.Empty(ex.MessageParameters);
    }

    [Fact]
    public void Constructor_ResourceWithIdentifier_SetsFormattedMessageAndParameter()
    {
        var ex = new NotFoundException("Order", 42);
        Assert.Equal("ORDER_NOT_FOUND", ex.Message);
        Assert.True(ex.MessageParameters.ContainsKey("Identifier"));
        Assert.Equal("42", ex.MessageParameters["Identifier"]);
    }

    [Fact]
    public void Constructor_WithInnerException_ChainsException()
    {
        var inner = new InvalidOperationException("inner");
        var ex = new NotFoundException("msg", inner);
        Assert.Same(inner, ex.InnerException);
    }

    private class SampleResource { }

    [Fact]
    public void Generic_Constructor_UsesTypeName()
    {
        var ex = new NotFoundException<SampleResource>();
        Assert.Equal("SAMPLERESOURCE_NOT_FOUND", ex.Message);
        Assert.Empty(ex.MessageParameters);
    }

    [Fact]
    public void Generic_Constructor_WithIdentifier_SetsParameter()
    {
        var ex = new NotFoundException<SampleResource>(99);
        Assert.Equal("SAMPLERESOURCE_NOT_FOUND", ex.Message);
        Assert.Equal("99", ex.MessageParameters["Identifier"]);
    }

    [Fact]
    public void IsServiceException()
    {
        var ex = new NotFoundException("R");
        Assert.IsAssignableFrom<ServiceException>(ex);
    }
}
