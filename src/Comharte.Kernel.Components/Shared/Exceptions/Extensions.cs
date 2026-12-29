namespace Comharte.Kernel.Components.Shared.Exceptions;

public static class Extensions
{
    private const string IsTransactionalKey = "IsTransactional";

    public static void SetTransactional(this Exception ex)
        => ex.Data[IsTransactionalKey] = true;

    public static bool IsTransactional(this Exception ex)
        => ex.Data.Contains(IsTransactionalKey) && ex.Data[IsTransactionalKey] is bool isTransactional && isTransactional;
}
