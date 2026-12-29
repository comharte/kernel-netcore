namespace Comharte.Kernel.Infrastructure.EventServices.Publishers;

public interface IEventPublisher
{
    public bool CanPublish(EventRoute route);

    public Task TryPublishAsync(Dictionary<EventRoute, Queue<RoutedEventEnvelope>> events, IEventPublisherResultBuilder resultBuilder, CancellationToken cancellationToken);
}