using Renoir.Application.DTOs;
using Renoir.Domain.Documents;

namespace Renoir.Application.Mappings;

public static class DocumentMapper
{
    public static DocumentItemDto ToItemDto(
        DocumentItem item)
    {
        return new DocumentItemDto(
            item.Id,
            item.Type,
            item.Description
        );
    }

    public static DocumentDto ToDto(
        Document document)
    {
        return new DocumentDto(
            document.Id,
            document.ProductId,
            document.Title.Value,
            document.Type,
            document.Status,
            document.ReleaseDate,
            document.Items
                .Select(ToItemDto)
                .ToList()
                .AsReadOnly()
        );
    }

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