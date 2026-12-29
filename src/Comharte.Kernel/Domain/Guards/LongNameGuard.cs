namespace Comharte.Kernel.Domain.Guards;

public class LongNameGuard : NameGuard
{
    public new static int MaxLength = 900;

    public LongNameGuard(string value) : base(value, false)
    {
        ThrowIfInvalid();
    }

    public static implicit operator LongNameGuard(string value) => new(value);

    public override void ThrowIfInvalid()
    {
        if (string.IsNullOrEmpty(_value))
            throw new DomainException("NAME_EMPTY");

        if (_value.Length > MaxLength)
            throw new DomainException("NAME_TOO_LONG_MAX");
    }
}
