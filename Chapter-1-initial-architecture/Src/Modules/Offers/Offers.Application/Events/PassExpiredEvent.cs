namespace EvolutionaryArchitecture.Fitnet.Modules.Offers.Application.Events;

public record PassExpiredEvent(Guid Id, Guid PassId, Guid CustomerId, DateTimeOffset OccurredDateTime) : IIntegrationEvent;
