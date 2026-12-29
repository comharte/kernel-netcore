namespace Comharte.Kernel.Models;

public interface IQuery : IRequest;

public interface IQuery<TQueryResult> : IQuery, IRequest<TQueryResult>
    where TQueryResult : IQueryResult;

public interface IQueryResult : IRequestResult;