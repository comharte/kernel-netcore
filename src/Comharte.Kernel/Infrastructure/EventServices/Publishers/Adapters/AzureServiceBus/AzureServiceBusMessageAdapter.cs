namespace Comharte.Kernel.Infrastructure.EventServices.Publishers.Adapters.AzureServiceBus
{
    internal class AzureServiceBusMessageAdapter : ServiceBusMessage
    {
        private readonly IEventIdentifier _eventIdentifier;

        public AzureServiceBusMessageAdapter(RoutedEventEnvelope routedEventEnvelope)
            : this(routedEventEnvelope.EventSubject, routedEventEnvelope.Envelope)
        { }

        private AzureServiceBusMessageAdapter(string subject, IEventEnvelope envelope)
            : base(envelope.Payload)
        {
            _eventIdentifier = envelope;
            Subject = subject;
            MessageId = envelope.EventId.ToString();
            CorrelationId = envelope.CorrelationId;
        }

        public IEventIdentifier EventIdentifier => _eventIdentifier;
    }
}