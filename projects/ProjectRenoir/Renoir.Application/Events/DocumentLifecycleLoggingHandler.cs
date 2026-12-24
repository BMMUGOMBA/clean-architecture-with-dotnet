using Microsoft.Extensions.Logging;
using Renoir.Domain.Events;

namespace Renoir.Application.Events;

public sealed class DocumentLifecycleLoggingHandler
    : IDomainEventHandler
{
    private readonly ILogger<DocumentLifecycleLoggingHandler> _logger;

    public DocumentLifecycleLoggingHandler(
        ILogger<DocumentLifecycleLoggingHandler> logger)
    {
        _logger = logger;
    }

    public bool CanHandle(IDomainEvent domainEvent)
    {
        return domainEvent is
            DocumentPublished or DocumentArchived;
    }

    public void Handle(IDomainEvent domainEvent)
    {
        switch (domainEvent)
        {
            case DocumentPublished published:
                _logger.LogInformation(
                    "Document {DocumentId} published for product {ProductId}",
                    published.DocumentId,
                    published.ProductId
                );
                break;

            case DocumentArchived archived:
                _logger.LogInformation(
                    "Document {DocumentId} archived for product {ProductId}",
                    archived.DocumentId,
                    archived.ProductId
                );
                break;

            default:
                throw new ArgumentException(
                    "Unsupported domain event.",
                    nameof(domainEvent)
                );
        }
    }
}