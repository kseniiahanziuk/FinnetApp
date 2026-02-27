namespace EvolutionaryArchitecture.Fitnet.Modules.Offers.Infrastructure.Database;

using Application.Outbox;
using Domain;
using Microsoft.EntityFrameworkCore;

internal sealed class OutboxRepository(OffersPersistence persistence) : IOutboxRepository
{
    public void Add(OutboxMessage message) => persistence.OutboxMessages.Add(message);

    public async Task<IReadOnlyList<OutboxMessage>> GetUnprocessedAsync(CancellationToken cancellationToken = default) =>
        await persistence.OutboxMessages
            .Where(m => m.ProcessedAt == null)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await persistence.SaveChangesAsync(cancellationToken);
}
