namespace Comharte.Kernel.Components.Identity;

public static class IdentityRegistration
{
    public static IServiceCollection AddIdentityProvider(this IServiceCollection services)
        => services.EnsureSingleRegistration<IdentityProvider>()
            .AddScoped<IdentityProvider>()
            .AddScoped<IIdentityProvider>(sp => sp.GetRequiredService<IdentityProvider>())
            .AddScoped<IIdentity>(sp => sp.GetRequiredService<IdentityProvider>().GetIdentity());
}
