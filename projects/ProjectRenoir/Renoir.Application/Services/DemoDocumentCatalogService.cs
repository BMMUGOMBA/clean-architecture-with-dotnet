using Renoir.Application.DTOs;
using Renoir.Application.Interfaces;
using Renoir.Domain.Documents;

namespace Renoir.Application.Services;

public sealed class DemoDocumentCatalogService : IDocumentCatalogService
{
    private readonly List<DocumentDto> _documents = new()
    {
        new DocumentDto(
            1,
            1,
            "Merchant Portal v1.2.0",
            DocumentType.ReleaseNote,
            DocumentStatus.Published,
            new DateOnly(2026, 12, 21),
            new List<DocumentItemDto>
            {
                new(
                    1,
                    DocumentItemType.BugFix,
                    "Fixed login timeout issue."
                ),
                new(
                    2,
                    DocumentItemType.NewFeature,
                    "Introduced transaction reporting."
                )
            }
        ),

        new DocumentDto(
            2,
            1,
            "Merchant Portal v1.3.0 Roadmap",
            DocumentType.Roadmap,
            DocumentStatus.Draft,
            new DateOnly(2027, 1, 15),
            new List<DocumentItemDto>
            {
                new(
                    3,
                    DocumentItemType.Requirement,
                    "Introduce multi-factor authentication."
                )
            }
        ),

        new DocumentDto(
            3,
            2,
            "RES Ticketing v2.0.0",
            DocumentType.ReleaseNote,
            DocumentStatus.Published,
            new DateOnly(2026, 12, 21),
            new List<DocumentItemDto>
            {
                new(
                    4,
                    DocumentItemType.NewFeature,
                    "Introduced automated ticket assignment."
                )
            }
        )
    };
    
    public IReadOnlyList<DocumentDto> GetDocumentsByProductId(int productId)
    {
        return _documents
            .Where(document => document.ProductId == productId)
            .ToList();
    }

    public DocumentDto?  GetDocumentById(int productId, int documentId)
    {
        return _documents.FirstOrDefault(
            document => 
                document.ProductId == productId && 
                document.Id == documentId
        );
    }
}