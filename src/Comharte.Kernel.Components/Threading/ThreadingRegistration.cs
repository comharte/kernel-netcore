namespace Comharte.Kernel.Components.Threading;

public static class ThreadingRegistration
{
    public static IServiceCollection AddThreading(this IServiceCollection services)
        => services
            .ThrowIfRegistered<ITaskHandlerFactory>()
            .AddSingleton<TaskHandlerFactoryContext>()
            .AddSingleton<TaskHandlerFactory>()
            .AddSingleton<ITaskHandlerFactory>(sp => sp.GetRequiredService<TaskHandlerFactory>());
}
