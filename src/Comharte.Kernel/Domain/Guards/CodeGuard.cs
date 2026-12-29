namespace Comharte.Kernel.Domain.Guards;

public class CodeGuard
{
    public static int MaxLength = 64;

    protected readonly string _value;

    protected CodeGuard(string value, bool validate)
    {
        _value = value;
        if (validate) ThrowIfInvalid();
    }

    public CodeGuard(string value) : this(value, true) { }

    public static implicit operator string(CodeGuard guard) => guard._value;

    public static implicit operator CodeGuard(string value) => new(value);

    public virtual void ThrowIfInvalid()
    {
        if (!CodeValidation.IsValid(_value))
            throw new DomainException("INVALID_CODE");

        if (_value.Length > MaxLength)
            throw new DomainException("CODE_TOO_LONG_MAX");
    }
}
