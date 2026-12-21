using Renoir.Application.DTOs;
using Renoir.Application.Interfaces;

namespace Renoir.Application.Tests.TestDoubles;

public sealed class SpyDocumentCatalogService
    : IDocumentCatalogService
{
    public int CallCount { get; private set; }

    public int? LastRequestedProductId { get; private set; }

    public IReadOnlyList<DocumentDto> Documents { get; set; }
        = Array.Empty<DocumentDto>();

    public IReadOnlyList<DocumentDto> GetDocumentsByProductId(
        int productId)
    {
        CallCount++;

        LastRequestedProductId = productId;

        return Documents;
    }

    public DocumentDto? GetDocumentById(
        int productId,
        int documentId)
    {
        return Documents.FirstOrDefault(
            document =>
                document.ProductId == productId &&
                document.Id == documentId
        );
    }
}