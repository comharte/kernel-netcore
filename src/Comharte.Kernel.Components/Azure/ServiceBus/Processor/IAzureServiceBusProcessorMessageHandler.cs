namespace Comharte.Kernel.Components.Azure.ServiceBus.Processor;

public interface IAzureServiceBusProcessorMessageHandler
{
    Task Handle(ProcessMessageEventArgs args, CancellationToken executionCancellation);
}
