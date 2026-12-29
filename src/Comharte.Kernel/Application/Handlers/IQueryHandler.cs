namespace Comharte.Kernel.Application.Handlers;

public interface IQueryHandler<in TQuery, TQueryResult> : IRequestHandler<TQuery, TQueryResult>
    where TQuery : IQuery<TQueryResult>
    where TQueryResult : IQueryResult;

public interface IQueryAuthorization<in TQuery> : IRequestAuthorization<TQuery>
    where TQuery : IQuery;

public interface IQueryValidator<in TQuery> : IRequestValidator<TQuery>
    where TQuery : IQuery;