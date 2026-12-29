namespace Comharte.Kernel.Components.Options;

public abstract class LockedOptions
{
    private bool _lock;

    protected LockedOptions()
    {
        _lock = false;
    }

    protected void Lock()
        => _lock = true;

    protected void ThrowIfLocked()
    {
        if (_lock)
        {
            throw new InternalServiceException($"{GetType().Name} is locked and cannot be modified after configuration.");
        }
    }

    protected T ThrowIfLocked<T>(T value)
    {
        ThrowIfLocked();
        return value;
    }

    protected T ThrowIfLocked<T>(Func<T> builder)
    {
        ThrowIfLocked();
        return builder();
    }

    protected void ThrowIfLocked(Action builder)
    {
        ThrowIfLocked();
        builder();
    }
}