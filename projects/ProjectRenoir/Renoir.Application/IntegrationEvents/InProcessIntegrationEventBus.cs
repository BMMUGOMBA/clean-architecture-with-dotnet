namespace Renoir.Application.IntegrationEvents;

public sealed class InProcessIntegrationEventBus<TEvent>
    : IIntegrationEventBus<TEvent>
{
    private readonly IReadOnlyList<
        IIntegrationEventHandler<TEvent>> _handlers;

    public InProcessIntegrationEventBus(
        IEnumerable<IIntegrationEventHandler<TEvent>>
            handlers)
    {
        _handlers = handlers.ToList();
    }

    public void Publish(TEvent integrationEvent)
    {
        ArgumentNullException.ThrowIfNull(integrationEvent);

        foreach (var handler in _handlers)
        {
            handler.Handle(integrationEvent);
        }
    }
}