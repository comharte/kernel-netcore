namespace Comharte.Kernel.Domain.Guards;

public class NameGuard
{
    public static int MaxLength = 255;

    protected readonly string _value;

    protected NameGuard(string value, bool validate)
    {
        _value = value;
        if (validate) ThrowIfInvalid();
    }

    public NameGuard(string value) : this(value, true) { }

    public static implicit operator string(NameGuard guard) => guard._value;

    public static implicit operator NameGuard(string value) => new(value);

    public virtual void ThrowIfInvalid()
    {
        if (string.IsNullOrEmpty(_value))
            throw new DomainException("NAME_EMPTY");

        if (_value.Length > MaxLength)
            throw new DomainException("NAME_TOO_LONG_MAX");
    }
}
