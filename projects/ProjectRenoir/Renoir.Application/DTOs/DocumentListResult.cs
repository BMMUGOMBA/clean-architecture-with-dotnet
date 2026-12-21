namespace Renoir.Application.DTOs;

public sealed record DocumentListResult(
    bool IsAllowed,
    IReadOnlyList<DocumentDto> Documents
);