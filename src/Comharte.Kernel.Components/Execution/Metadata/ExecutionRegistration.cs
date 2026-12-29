namespace Comharte.Kernel.Components.Execution.Metadata;

public static class ExecutionRegistration
{
    public static IServiceCollection AddExecution(this IServiceCollection services)
        => services.ThrowIfRegistered<IExecutionMetadataProvider>()
            .AddScoped<IExecutionMetadataProvider, ExecutionMetadataProvider>()
            .AddScoped<IExecutionMetadata>(sp => sp.GetRequiredService<IExecutionMetadataProvider>().GetCurrent());
}
