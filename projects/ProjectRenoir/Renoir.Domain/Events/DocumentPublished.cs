namespace Renoir.Domain.Events;

public sealed record DocumentPublished(
    int DocumentId,
    int ProductId
) : IDomainEvent;