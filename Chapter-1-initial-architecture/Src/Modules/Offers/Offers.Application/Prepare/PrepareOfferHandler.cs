namespace EvolutionaryArchitecture.Fitnet.Modules.Offers.Application.Prepare;

using Domain;
using Events;

public sealed class PrepareOfferHandler(IOfferRepository offerRepository, IEventBus eventBus, TimeProvider timeProvider)
{
    public async Task HandleAsync(Guid customerId, CancellationToken cancellationToken)
    {
        var nowDate = timeProvider.GetUtcNow();
        var offer = Offer.PrepareStandardPassExtension(customerId, nowDate);

        offerRepository.Add(offer);
        await offerRepository.SaveChangesAsync(cancellationToken);

        var offerPreparedEvent = OfferPreparedEvent.Create(offer.Id, offer.CustomerId, timeProvider.GetUtcNow());
        await eventBus.PublishAsync(offerPreparedEvent, cancellationToken);
    }
}
