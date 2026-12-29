namespace Comharte.Kernel.Application.Orchestrators;

internal class TransactionException : InternalServiceException
{
    public TransactionException()
        : base("Transaction could not be committed and was rolled back.")
    { }
}
