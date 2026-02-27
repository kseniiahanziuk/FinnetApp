namespace EvolutionaryArchitecture.Fitnet.Modules.Offers.Infrastructure.Database;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

internal sealed class OffersPersistenceFactory : IDesignTimeDbContextFactory<OffersPersistence>
{
    public OffersPersistence CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<OffersPersistence>()
            .UseNpgsql("Host=localhost;Database=fitnet;Username=admin;Password=secret")
            .Options;

        return new OffersPersistence(options);
    }
}
