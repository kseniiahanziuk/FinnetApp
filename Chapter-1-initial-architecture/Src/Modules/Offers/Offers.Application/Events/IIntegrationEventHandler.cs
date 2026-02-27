namespace EvolutionaryArchitecture.Fitnet.Modules.Offers.Application.Events;

using MediatR;

public interface IIntegrationHandler<in TEvent> : INotificationHandler<TEvent> where TEvent : IIntegrationEvent;
