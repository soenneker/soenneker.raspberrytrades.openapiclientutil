using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.RaspberryTrades.HttpClients.Registrars;
using Soenneker.RaspberryTrades.OpenApiClientUtil.Abstract;

namespace Soenneker.RaspberryTrades.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class RaspberryTradesOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="RaspberryTradesOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddRaspberryTradesOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddRaspberryTradesOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IRaspberryTradesOpenApiClientUtil, RaspberryTradesOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="RaspberryTradesOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddRaspberryTradesOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddRaspberryTradesOpenApiHttpClientAsSingleton()
                .TryAddScoped<IRaspberryTradesOpenApiClientUtil, RaspberryTradesOpenApiClientUtil>();

        return services;
    }
}
