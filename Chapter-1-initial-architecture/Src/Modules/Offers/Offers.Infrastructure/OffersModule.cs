namespace EvolutionaryArchitecture.Fitnet.Modules.Offers.Infrastructure;

using Application.Outbox;
using Application.Prepare;
using Database;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Outbox;

public static class OffersModule
{
    public static IServiceCollection AddOffers(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDatabase(configuration);

        // Application handlers
        services.AddScoped<PrepareOfferHandler>();
        services.AddScoped<PassExpiredHandler>();

        // Outbox processor (scoped — created per background-service iteration)
        services.AddScoped<OutboxProcessor>();

        // Background service that drives the outbox loop
        services.AddHostedService<OutboxBackgroundService>();

        return services;
    }

    public static IApplicationBuilder UseOffers(this IApplicationBuilder applicationBuilder)
    {
        applicationBuilder.UseDatabase();
        return applicationBuilder;
    }
}
