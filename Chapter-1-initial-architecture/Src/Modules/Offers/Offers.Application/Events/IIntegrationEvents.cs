namespace EvolutionaryArchitecture.Fitnet.Modules.Offers.Application.Events;

using MediatR;

public interface IIntegrationEvent : INotification
{
    Guid Id { get; }
    DateTimeOffset OccurredDateTime { get; }
}
