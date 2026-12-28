namespace Renoir.Notifications.Api.Contracts;

public sealed record DocumentRenamedRequest(
    Guid EventId,
    int ProductId,
    int DocumentId
);