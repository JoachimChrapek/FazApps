using Microsoft.Extensions.DependencyInjection;

namespace FazApps.Json;

public static class DependencyInjection
{
    public static IServiceCollection AddJson(this IServiceCollection services)
    {
        services.AddTransient<IJsonUtility, JsonUtility>();

        return services;
    }
}