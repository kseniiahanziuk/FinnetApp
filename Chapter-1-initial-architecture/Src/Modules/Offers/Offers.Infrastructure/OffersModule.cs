namespace EvolutionaryArchitecture.Fitnet.Modules.Offers.Infrastructure;

using Application.Prepare;
using Database;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public static class OffersModule
{
    public static IServiceCollection AddOffers(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDatabase(configuration);
        services.AddScoped<PrepareOfferHandler>();
        services.AddScoped<PassExpiredHandler>();

        return services;
    }

    public static IApplicationBuilder UseOffers(this IApplicationBuilder applicationBuilder)
    {
        applicationBuilder.UseDatabase();

        return applicationBuilder;
    }
}
