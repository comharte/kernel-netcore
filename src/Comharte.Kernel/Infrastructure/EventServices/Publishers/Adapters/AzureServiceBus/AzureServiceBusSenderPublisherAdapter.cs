namespace Comharte.Kernel.Infrastructure.EventServices.Publishers.Adapters.AzureServiceBus;

internal class AzureServiceBusSenderPublisherAdapter : IEventPublisher
{
    private readonly IAzureServiceBusSenderFactory _senderFactory;

    private readonly ILogger<AzureServiceBusSenderPublisherAdapter> _logger;

    public AzureServiceBusSenderPublisherAdapter(IAzureServiceBusSenderFactory senderFactory, ILogger<AzureServiceBusSenderPublisherAdapter> logger)
    {
        _senderFactory = senderFactory;
        _logger = logger;
    }

    public bool CanPublish(EventRoute route)
        => route.IsAzureServiceBusRoute();

    public async Task TryPublishAsync(Dictionary<EventRoute, Queue<RoutedEventEnvelope>> events, IEventPublisherResultBuilder resultBuilder, CancellationToken cancellationToken)
        => await Task.WhenAll(events.Select(e => TryPublishRouteAsync(e.Key, e.Value, resultBuilder, cancellationToken)));

    private async Task TryPublishRouteAsync(EventRoute route, Queue<RoutedEventEnvelope> events, IEventPublisherResultBuilder resultBuilder, CancellationToken cancellationToken)
    {
        var sender = _senderFactory.CreateSender(route.Path);

        if (events.Count == 1)
        {
            await TryPublishSingleAsync(sender, new AzureServiceBusMessageAdapter(events.Dequeue()), resultBuilder, cancellationToken);
            return;
        }

        while (events.Count > 0)
        {
            try
            {
                await TryPublishBatchAsync(route, sender, events, resultBuilder, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Could not publish event batch.");
                resultBuilder.AddInternalPublisherFailuers(events.Select(e => e.Envelope), route.Path);
            }
        }
    }

    private async Task TryPublishSingleAsync(IAzureServiceBusSender sender, AzureServiceBusMessageAdapter message, IEventPublisherResultBuilder resultBuilder, CancellationToken cancellationToken)
    {
        try
        {
            await sender.SendMessageAsync(message, cancellationToken);
            resultBuilder.AddCompleted(message.EventIdentifier);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not publish event.");
            resultBuilder.AddInternalPublisherFailuer(message.EventIdentifier, message.Subject);
        }
    }

    private static async Task<AzureServiceBusMessageBatchAdapter> CreateBatch(IAzureServiceBusSender sender, CancellationToken cancellationToken)
    {
        var batch = await sender.CreateMessageBatchAsync(cancellationToken);
        return new AzureServiceBusMessageBatchAdapter(batch);
    }

    private async Task TryPublishBatchAsync(EventRoute route, IAzureServiceBusSender sender, Queue<RoutedEventEnvelope> events, IEventPublisherResultBuilder resultBuilder, CancellationToken cancellationToken)
    {
        var batch = await CreateBatch(sender, cancellationToken);

        while (events.TryPeek(out var eventEnvelope)
            && batch.TryAddMessage(new AzureServiceBusMessageAdapter(eventEnvelope)))
        {
            events.Dequeue();
        }

        try
        {
            await sender.SendMessagesAsync(batch, cancellationToken);
            resultBuilder.AddCompleted(batch.EventIdentifiers);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not publish event batch.");
            resultBuilder.AddInternalPublisherFailuers(batch.EventIdentifiers, route.Path);
        }
    }
}