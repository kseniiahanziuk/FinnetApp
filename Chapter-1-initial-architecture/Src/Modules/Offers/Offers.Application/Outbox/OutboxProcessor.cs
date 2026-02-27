namespace EvolutionaryArchitecture.Fitnet.Modules.Offers.Application.Outbox;

using System.Text.Json;
using Domain;
using Events;
using Prepare;
using Sagas;
using Microsoft.Extensions.Logging;

public sealed class OutboxProcessor(
    IOutboxRepository outboxRepository,
    ISagaRepository sagaRepository,
    IEventBus eventBus,
    TimeProvider timeProvider,
    ILogger<OutboxProcessor> logger)
{
    private static readonly Action<ILogger, Guid, string, DateTime?, Exception?> LogMessageProcessed =
        LoggerMessage.Define<Guid, string, DateTime?>(
            LogLevel.Information,
            new EventId(1, "OutboxMessageProcessed"),
            "Outbox message {Id} ({Type}) processed at {Time}");

    private static readonly Action<ILogger, Guid, Exception?> LogMessageFailed =
        LoggerMessage.Define<Guid>(
            LogLevel.Error,
            new EventId(2, "OutboxMessageFailed"),
            "Failed to process outbox message {Id}");

    public async Task ProcessAsync(CancellationToken cancellationToken)
    {
        var messages = await outboxRepository.GetUnprocessedAsync(cancellationToken);

        foreach (var message in messages)
        {
            try
            {
                await HandleMessageAsync(message, cancellationToken);
                message.MarkAsProcessed();
                LogMessageProcessed(logger, message.Id, message.Type, message.ProcessedAt, null);
            }
            catch (Exception ex)
            {
                LogMessageFailed(logger, message.Id, ex);
            }
        }

        await outboxRepository.SaveChangesAsync(cancellationToken);
    }

    private async Task HandleMessageAsync(OutboxMessage message, CancellationToken cancellationToken)
    {
        if (message.Type != nameof(OfferPreparedEvent))
        {
            return;
        }

        var doc = JsonDocument.Parse(message.Payload);
        var offerId = doc.RootElement.GetProperty("offerId").GetGuid();
        var customerId = doc.RootElement.GetProperty("customerId").GetGuid();
        var correlationId = Guid.Parse(message.CorrelationId);

        var @event = OfferPreparedEvent.Create(offerId, customerId, timeProvider.GetUtcNow());
        await eventBus.PublishAsync(@event, cancellationToken);

        var saga = await sagaRepository.FindByCorrelationIdAsync(correlationId, cancellationToken);
        if (saga is not null)
        {
            saga.Complete();
            await sagaRepository.SaveChangesAsync(cancellationToken);
        }
    }
}
