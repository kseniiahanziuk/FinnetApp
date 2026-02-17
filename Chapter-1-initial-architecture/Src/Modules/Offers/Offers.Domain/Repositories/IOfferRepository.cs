namespace EvolutionaryArchitecture.Fitnet.Modules.Offers.Domain;

public interface IOfferRepository
{
    void Add(Offer offer);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
