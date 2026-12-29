namespace Comharte.Kernel.Application.Services;

internal interface IEventService
{
    public Task SaveEventsAsync(Queue<object> events, CancellationToken cancellationToken);

    public Task PublishAsync(CancellationToken cancellationToken);
}