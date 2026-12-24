using Renoir.Domain.Events;

namespace Renoir.Application.Events;

public sealed class DomainEventDispatcher
{
    private readonly IReadOnlyList<IDomainEventHandler> _handlers;

    public DomainEventDispatcher(
        IEnumerable<IDomainEventHandler> handlers)
    {
        ArgumentNullException.ThrowIfNull(handlers);

        _handlers = handlers.ToList().AsReadOnly();
    }

    public void Dispatch(
        IEnumerable<IDomainEvent> domainEvents)
    {
        ArgumentNullException.ThrowIfNull(domainEvents);

        foreach (var domainEvent in domainEvents.ToArray())
        {
            bool handled = false;

            foreach (var handler in _handlers)
            {
                if (!handler.CanHandle(domainEvent))
                {
                    continue;
                }

                handler.Handle(domainEvent);

                handled = true;
            }

            if (!handled)
            {
                throw new InvalidOperationException(
                    $"No handler registered for " +
                    $"{domainEvent.GetType().Name}."
                );
            }
        }
    }
}