using Renoir.Application.DTOs;
using Renoir.Application.Interfaces;

namespace Renoir.Application.Tests.TestDoubles;

public sealed class UnavailableDocumentCatalogService
    : IDocumentCatalogService
{
    public int CallCount { get; private set; }

    public IReadOnlyList<DocumentDto> GetDocumentsByProductId(
        int productId)
    {
        CallCount++;

        throw new TimeoutException(
            "Simulated storage timeout."
        );
    }

    public DocumentDto? GetDocumentById(
        int productId,
        int documentId)
    {
        throw new TimeoutException(
            "Simulated storage timeout."
        );
    }
}