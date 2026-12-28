namespace Renoir.Application.IntegrationEvents;

public interface IIntegrationEventBus<TEvent>
{
    void Publish(TEvent integrationEvent);
}