namespace Comharte.Kernel.Components.Http.WellKnownHeaders;

public static class WellKnownHeadersRegistration
{
    public static IServiceCollection AddHttpWellKnownHeadersDefaultsIfNotRegistered(this IServiceCollection services)
    {
        services.AddSingleton<DefaultHttpWellKnownHeaders>();

        if (!services.IsRegistered<IHttpWellKnownHeaders>())
        {
            services.AddSingleton<IHttpWellKnownHeaders>(sp => sp.GetRequiredService<DefaultHttpWellKnownHeaders>());
        }

        if (!services.IsRegistered<IHttpWellKnownProtectedHeaders>())
        {
            services.AddSingleton<IHttpWellKnownProtectedHeaders>(sp => sp.GetRequiredService<DefaultHttpWellKnownHeaders>());
        }

        return services;
    }
}