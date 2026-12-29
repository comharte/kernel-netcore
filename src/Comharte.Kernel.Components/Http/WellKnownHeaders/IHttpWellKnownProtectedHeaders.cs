namespace Comharte.Kernel.Components.Http.WellKnownHeaders;

public interface IHttpWellKnownProtectedHeaders
{
    public bool IsProtected(string headerName);
}
