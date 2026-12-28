using Renoir.Domain.Documents;

namespace Renoir.Persistence.Repositories;

public sealed class InMemoryDocumentRepository
    : IDocumentRepository
{
    private readonly Dictionary<int, Document> _documents =
        new();

    public Document? FindById(
        int productId,
        int documentId)
    {
        if (!_documents.TryGetValue(
            documentId,
            out var document))
        {
            return null;
        }

        return document.ProductId == productId
            ? document
            : null;
    }

    public void Save(Document document)
    {
        ArgumentNullException.ThrowIfNull(document);

        if (_documents.TryGetValue(
                document.Id,
                out var existingDocument) &&
            existingDocument.ProductId != document.ProductId)
        {
            throw new InvalidOperationException(
                "The document ID belongs to another product."
            );
        }

        _documents[document.Id] = document;
    }
}