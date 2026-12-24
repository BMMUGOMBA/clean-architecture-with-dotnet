using Renoir.Domain.Events;

namespace Renoir.Application.Events;

public interface IDomainEventHandler
{
    bool CanHandle(IDomainEvent domainEvent);
    void Handle(IDomainEvent domainEvent);
}