namespace Comharte.Kernel.Application.Handlers;

public interface INotificationHandler<in TNotification> : IRequestHandler<TNotification>
    where TNotification : INotification;

public interface INotificationAuthorization<in TNotification> : IRequestAuthorization<TNotification>
    where TNotification : INotification;

public interface INotificationValidator<in TNotification> : IRequestValidator<TNotification>
    where TNotification : INotification;