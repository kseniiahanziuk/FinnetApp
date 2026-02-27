namespace EvolutionaryArchitecture.Fitnet.Modules.Offers.Infrastructure.Database;

using Domain;

internal sealed class OfferRepository(OffersPersistence persistence) : IOfferRepository
{
    public void Add(Offer offer) => persistence.Offers.Add(offer);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await persistence.SaveChangesAsync(cancellationToken);
}
