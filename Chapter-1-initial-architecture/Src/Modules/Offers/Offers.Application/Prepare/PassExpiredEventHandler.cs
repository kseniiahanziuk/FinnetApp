namespace EvolutionaryArchitecture.Fitnet.Modules.Offers.Application.Prepare;

using Events;

public sealed class PassExpiredHandler(PrepareOfferHandler prepareOfferHandler) : IIntegrationHandler<PassExpiredEvent>
{
    public async Task Handle(PassExpiredEvent @event, CancellationToken cancellationToken) =>
        await prepareOfferHandler.HandleAsync(@event.CustomerId, cancellationToken);
}
