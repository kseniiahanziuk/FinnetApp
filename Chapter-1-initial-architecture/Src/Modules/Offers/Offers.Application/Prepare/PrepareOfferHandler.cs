namespace EvolutionaryArchitecture.Fitnet.Modules.Offers.Application.Prepare;

using System.Text.Json;
using Domain;
using Outbox;
using Sagas;

public sealed class PrepareOfferHandler(
    IOfferRepository offerRepository,
    IOutboxRepository outboxRepository,
    ISagaRepository sagaRepository,
    TimeProvider timeProvider)
{
    public async Task HandleAsync(Guid customerId, CancellationToken cancellationToken)
    {
        var existingSaga = await sagaRepository.FindByCorrelationIdAsync(customerId, cancellationToken);
        if (existingSaga is not null)
        {
            return;
        }

        var nowDate = timeProvider.GetUtcNow();

        var offer = Offer.PrepareStandardPassExtension(customerId, nowDate);
        offerRepository.Add(offer);

        var payload = JsonSerializer.Serialize(new { @event = "OfferPrepared", offerId = offer.Id, customerId });
        var outboxMessage = OutboxMessage.Create(
            type: nameof(OfferPreparedEvent),
            payload: payload,
            correlationId: customerId.ToString());
        outboxRepository.Add(outboxMessage);

        var saga = OfferSaga.Start(correlationId: customerId);
        sagaRepository.Add(saga);

        await offerRepository.SaveChangesAsync(cancellationToken);
    }
}
