using Renoir.Domain.Documents;

namespace Renoir.Persistence.Models;

public sealed record StoredDocumentItem(
    int Id,
    DocumentItemType Type,
    string Description
);