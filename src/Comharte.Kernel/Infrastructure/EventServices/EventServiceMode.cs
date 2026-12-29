namespace Comharte.Kernel.Infrastructure.EventServices;

public enum EventServiceMode
{
    SERVER,
    SERVER_WITHOUT_OUTBOX,
    WORKER,
}
