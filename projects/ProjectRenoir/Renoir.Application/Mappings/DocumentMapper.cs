using Renoir.Application.DTOs;

namespace Renoir.Application.Mappings;

public static class DocumentMapper
{
    public static DocumentSummaryDto ToSummary(
        DocumentDto document)
    {
        return new DocumentSummaryDto(
            document.Id,
            document.ProductId,
            document.Title,
            document.Type,
            document.Status,
            document.ReleaseDate,
            document.Items.Count
        );
    }
}