namespace EvolutionaryArchitecture.Fitnet.Modules.Offers.Application.Events;

public interface IEventBus
{
    Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default) where TEvent : IIntegrationEvent;
}
