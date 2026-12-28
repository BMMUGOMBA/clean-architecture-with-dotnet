namespace Renoir.Application.IntegrationEvents;

public sealed record DocumentRenamedIntegrationEvent(
    Guid EventId,
    int ProductId,
    int DocumentId
);