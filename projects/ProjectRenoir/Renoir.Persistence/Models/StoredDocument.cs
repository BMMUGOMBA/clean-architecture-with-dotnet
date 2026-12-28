using Renoir.Domain.Documents;

namespace Renoir.Persistence.Models;

public sealed record StoredDocument(
    int Id,
    int ProductId,
    string Title,
    DocumentType Type,
    DocumentStatus Status,
    DateOnly ReleaseDate,
    List<StoredDocumentItem> Items
);