namespace Comharte.Kernel.Domain.Guards;

public class GlobalIdGuard
{
    private readonly Guid _value;

    public GlobalIdGuard(Guid value)
    {
        _value = value;
        ThrowIfInvalid();
    }

    public static implicit operator Guid(GlobalIdGuard guard) => guard._value;

    public static implicit operator GlobalIdGuard(Guid value) => new(value);

    public void ThrowIfInvalid()
    {
        if (_value == Guid.Empty)
            throw new DomainException("GLOBAL_ID_EMPTY");
    }
}
