namespace Comharte.Kernel.Components.Tests.Unit.Agents.Azure.ServiceBus;

public class AzureServiceBusProcessorErrorHandlerTests
{
    [Fact]
    public void IsExceptionCritical_TimeoutException_ReturnsTrue()
        => Assert.True(AzureServiceBusProcessorErrorHandler.IsExceptionCritical(new TimeoutException()));

    [Fact]
    public void IsExceptionCritical_WebSocketException_ReturnsTrue()
        => Assert.True(AzureServiceBusProcessorErrorHandler.IsExceptionCritical(new WebSocketException()));

    [Fact]
    public void IsExceptionCritical_UnauthorizedAccessException_ReturnsTrue()
        => Assert.True(AzureServiceBusProcessorErrorHandler.IsExceptionCritical(new UnauthorizedAccessException()));

    [Theory]
    [InlineData(ServiceBusFailureReason.MessagingEntityNotFound)]
    [InlineData(ServiceBusFailureReason.MessagingEntityDisabled)]
    [InlineData(ServiceBusFailureReason.ServiceCommunicationProblem)]
    public void IsExceptionCritical_CriticalServiceBusException_ReturnsTrue(ServiceBusFailureReason reason)
        => Assert.True(AzureServiceBusProcessorErrorHandler.IsExceptionCritical(
            new ServiceBusException("test", reason)));

    [Theory]
    [InlineData(ServiceBusFailureReason.GeneralError)]
    [InlineData(ServiceBusFailureReason.MessageLockLost)]
    [InlineData(ServiceBusFailureReason.SessionLockLost)]
    [InlineData(ServiceBusFailureReason.MessageSizeExceeded)]
    public void IsExceptionCritical_NonCriticalServiceBusException_ReturnsFalse(ServiceBusFailureReason reason)
        => Assert.False(AzureServiceBusProcessorErrorHandler.IsExceptionCritical(
            new ServiceBusException("test", reason)));

    [Fact]
    public void IsExceptionCritical_InvalidOperationException_ReturnsFalse()
        => Assert.False(AzureServiceBusProcessorErrorHandler.IsExceptionCritical(new InvalidOperationException()));

    [Fact]
    public void IsExceptionCritical_ArgumentException_ReturnsFalse()
        => Assert.False(AzureServiceBusProcessorErrorHandler.IsExceptionCritical(new ArgumentException()));
}
