namespace Renoir.Application.IntegrationEvents;

public interface IIntegrationEventHandler<TEvent>
{
    void Handle(TEvent integrationEvent);
}