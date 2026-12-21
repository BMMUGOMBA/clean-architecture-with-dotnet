using Renoir.Application.DTOs;

namespace Renoir.Application.Interfaces;

public interface IDocumentCatalogService
{
    IReadOnlyList<DocumentDto> GetDocumentsByProductId(int productId);

    DocumentDto? GetDocumentById(int productId, int documentId);
}