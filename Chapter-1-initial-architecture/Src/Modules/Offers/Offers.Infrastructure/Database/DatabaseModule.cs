namespace EvolutionaryArchitecture.Fitnet.Modules.Offers.Infrastructure.Database;

using Application.Outbox;
using Application.Sagas;
using Domain;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

internal static class DatabaseModule
{
    internal static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<OffersPersistenceOptions>(
            configuration.GetSection(OffersPersistenceOptions.SectionName));
        services.AddOptionsWithValidateOnStart<OffersPersistenceOptions>();

        services.AddDbContext<OffersPersistence>((serviceProvider, options) =>
        {
            var persistenceOptions = serviceProvider.GetRequiredService<IOptions<OffersPersistenceOptions>>();
            options.UseNpgsql(persistenceOptions.Value.Offers);
        });

        services.AddScoped<IOfferRepository, OfferRepository>();
        services.AddScoped<IOutboxRepository, OutboxRepository>();
        services.AddScoped<ISagaRepository, SagaRepository>();

        return services;
    }

    internal static IApplicationBuilder UseDatabase(this IApplicationBuilder applicationBuilder)
    {
        applicationBuilder.UseAutomaticMigrations();
        return applicationBuilder;
    }
}
