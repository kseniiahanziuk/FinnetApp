namespace EvolutionaryArchitecture.Fitnet.Modules.Offers.Application.Outbox;

using Domain;

public interface IOutboxRepository
{
    void Add(OutboxMessage message);
    Task<IReadOnlyList<OutboxMessage>> GetUnprocessedAsync(CancellationToken cancellationToken = default);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
