namespace Comharte.Kernel.Domain.Guards;

public class UniqueCodeGuard : CodeGuard
{
    private readonly bool _isUnique;

    public static implicit operator UniqueCodeGuard((string value, bool isUnique) tuple) => new(tuple.value, tuple.isUnique);

    public UniqueCodeGuard(string value, bool isUnique) : base(value, false)
    {
        _isUnique = isUnique;
        ThrowIfInvalid();
    }

    public override void ThrowIfInvalid()
    {
        if (!_isUnique)
            throw new DomainException("UNIQUE_CODE_ALREADY_EXISTS");

        base.ThrowIfInvalid();
    }
}
