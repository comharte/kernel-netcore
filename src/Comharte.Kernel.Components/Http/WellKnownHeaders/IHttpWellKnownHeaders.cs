namespace Comharte.Kernel.Components.Http.WellKnownHeaders;

public interface IHttpWellKnownHeaders
{
    public bool TryFindCorrelationId(IHeaderDictionary request, [MaybeNullWhen(false)] out string correlationId);

    public bool TryFindRequestId(IHeaderDictionary request, [MaybeNullWhen(false)] out string requestId);

    public bool TryFindCausationId(IHeaderDictionary request, [MaybeNullWhen(false)] out string causationId);
}

