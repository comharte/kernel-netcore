namespace Comharte.Kernel.Application.Handlers;

public interface ICommandHandler<in TCommand> : IRequestHandler<TCommand>
    where TCommand : ICommand;

public interface ICommandAuthorization<in TCommand> : IRequestAuthorization<TCommand>
    where TCommand : ICommand;

public interface ICommandValidator<in TCommand> : IRequestValidator<TCommand>
    where TCommand : ICommand;