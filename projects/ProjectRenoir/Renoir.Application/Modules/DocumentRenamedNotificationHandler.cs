using Microsoft.Extensions.Logging;
using Renoir.Application.IntegrationEvents;

namespace Renoir.Application.Modules.Notifications;

public sealed class DocumentRenamedNotificationHandler
    : IIntegrationEventHandler<
        DocumentRenamedIntegrationEvent>
{
    private readonly ILogger<
        DocumentRenamedNotificationHandler> _logger;

    public DocumentRenamedNotificationHandler(
        ILogger<DocumentRenamedNotificationHandler> logger)
    {
        _logger = logger;
    }

    public void Handle(
        DocumentRenamedIntegrationEvent integrationEvent)
    {
        _logger.LogInformation(
            "Document {DocumentId} in product {ProductId} " +
            "was renamed. Event ID: {EventId}",
            integrationEvent.DocumentId,
            integrationEvent.ProductId,
            integrationEvent.EventId
        );
    }
}