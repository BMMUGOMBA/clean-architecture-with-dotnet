namespace Renoir.Application.DTOs;

public sealed record DocumentSummaryListResult(
    bool IsAllowed,
    IReadOnlyList<DocumentSummaryDto> Documents
);