using Renoir.Domain.Documents;

namespace Renoir.Application.DTOs;

public sealed record DocumentDto(
    int Id,
    int ProductId,
    string Title,
    DocumentType Type,
    DocumentStatus Status,
    DateOnly ReleaseDate,
    IReadOnlyList<DocumentItemDto> Items
);