namespace Renoir.Domain.Events;

public sealed record DocumentArchived(
    int DocumentId,
    int ProductId
) : IDomainEvent;