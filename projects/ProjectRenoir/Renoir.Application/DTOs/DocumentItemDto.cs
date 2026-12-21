using Renoir.Domain.Documents;

namespace Renoir.Application.DTOs;

public sealed record DocumentItemDto(
    int Id,
    DocumentItemType Type,
    string Description
);