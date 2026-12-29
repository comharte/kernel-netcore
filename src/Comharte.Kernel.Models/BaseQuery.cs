namespace Comharte.Kernel.Models;

public abstract record BaseQuery
{
    public int? Page { get; init; }

    public int? PageSize { get; init; }

    public string[]? Sorts { get; init; }
}
