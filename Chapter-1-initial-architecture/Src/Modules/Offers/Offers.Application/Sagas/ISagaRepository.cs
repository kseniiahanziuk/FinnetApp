namespace EvolutionaryArchitecture.Fitnet.Modules.Offers.Application.Sagas;

using Domain;

public interface ISagaRepository
{
    void Add(OfferSaga saga);
    Task<OfferSaga?> FindByCorrelationIdAsync(Guid correlationId, CancellationToken cancellationToken = default);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
