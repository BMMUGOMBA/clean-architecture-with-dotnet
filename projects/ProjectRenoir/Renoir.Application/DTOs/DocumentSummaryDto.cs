using Renoir.Domain.Documents;

namespace Renoir.Application.DTOs;

public sealed record DocumentSummaryDto(
    int Id,
    int ProductId,
    string Title,
    DocumentType Type,
    DocumentStatus Status,
    DateOnly ReleaseDate,
    int ItemCount
);