namespace Comharte.Kernel.Models;

public interface IRequest;

public interface IRequest<Result> : IRequest
    where Result : IRequestResult;

public interface IRequestResult;