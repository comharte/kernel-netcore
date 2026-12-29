namespace Comharte.Kernel.Components.Azure.ServiceBus.Processor;

internal interface IAzureServiceBusProcessorErrorHandler
{
    Task Handle(AzureServiceBusProcessor processor, ProcessErrorEventArgs error);
}
