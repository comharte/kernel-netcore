namespace Comharte.Kernel.Tests.Unit.Application.AuditContext;

public class ApplicationAuditContextProviderTests
{
    [Fact]
    public void GetCurrent_WhenNotSet_ThrowsInternalServiceException()
    {
        var provider = new ApplicationAuditContextProvider();

        Assert.Throws<InternalServiceException>(() => provider.GetCurrent());
    }

    [Fact]
    public void SetCurrent_WhenNotSet_SetsContext()
    {
        var provider = new ApplicationAuditContextProvider();
        var context = new ApplicationAuditContext(Guid.NewGuid().ToString(), DateTime.UtcNow);

        provider.SetCurrent(context);

        Assert.Same(context, provider.GetCurrent());
    }

    [Fact]
    public void GetCurrent_AfterSet_ReturnsSetContext()
    {
        var provider = new ApplicationAuditContextProvider();
        var context = new ApplicationAuditContext(Guid.NewGuid().ToString(), DateTime.UtcNow);
        provider.SetCurrent(context);

        var result = provider.GetCurrent();

        Assert.Same(context, result);
    }

    [Fact]
    public void SetCurrent_WhenAlreadySet_ThrowsInternalServiceException()
    {
        var provider = new ApplicationAuditContextProvider();
        var context = new ApplicationAuditContext(Guid.NewGuid().ToString(), DateTime.UtcNow);
        provider.SetCurrent(context);

        Assert.Throws<InternalServiceException>(() => provider.SetCurrent(context));
    }
}
