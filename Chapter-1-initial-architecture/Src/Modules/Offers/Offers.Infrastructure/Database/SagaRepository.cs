namespace EvolutionaryArchitecture.Fitnet.Modules.Offers.Infrastructure.Database;

using Application.Sagas;
using Domain;
using Microsoft.EntityFrameworkCore;

internal sealed class SagaRepository(OffersPersistence persistence) : ISagaRepository
{
    public void Add(OfferSaga saga) => persistence.OfferSagas.Add(saga);

    public async Task<OfferSaga?> FindByCorrelationIdAsync(Guid correlationId, CancellationToken cancellationToken = default) =>
        await persistence.OfferSagas
            .FirstOrDefaultAsync(s => s.CorrelationId == correlationId, cancellationToken);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await persistence.SaveChangesAsync(cancellationToken);
}
