using Renoir.Application.DTOs;
using Renoir.Application.Interfaces;
using Renoir.Application.Mappings;
using Renoir.Domain.Documents;

namespace Renoir.Application.Services;

public sealed class DemoDocumentCatalogService
    : IDocumentCatalogService
{
    private readonly IReadOnlyList<Document> _documents =
        CreateDocuments();

    private static IReadOnlyList<Document> CreateDocuments()
    {
        // Document 1: Merchant Portal Release Notes

        var merchantRelease = Document.CreateReleaseNote(
            1,
            1,
            new DocumentTitle("Merchant Portal v1.2.0"),
            new DateOnly(2026, 12, 21)
        );

        merchantRelease.AddItem(
            1,
            DocumentItemType.BugFix,
            "Fixed login timeout issue."
        );

        merchantRelease.AddItem(
            2,
            DocumentItemType.NewFeature,
            "Introduced transaction reporting."
        );

        merchantRelease.Publish();

        // Document 2: Merchant Portal Roadmap

        var merchantRoadmap = Document.CreateRoadmap(
            2,
            1,
            new DocumentTitle("Merchant Portal v1.3.0 Roadmap"),
            new DateOnly(2027, 1, 15)
        );

        merchantRoadmap.AddItem(
            3,
            DocumentItemType.Requirement,
            "Introduce multi-factor authentication."
        );

        // Document 3: RES Ticketing Release Notes

        var ticketingRelease = Document.CreateReleaseNote(
            3,
            2,
            new DocumentTitle("RES Ticketing v2.0.0"),
            new DateOnly(2026, 12, 21)
        );

        ticketingRelease.AddItem(
            4,
            DocumentItemType.NewFeature,
            "Introduced automated ticket assignment."
        );

        ticketingRelease.Publish();

        // These are demonstration records, not new
        // publication operations requiring notification.

        merchantRelease.ClearDomainEvents();
        ticketingRelease.ClearDomainEvents();

        return new List<Document>
        {
            merchantRelease,
            merchantRoadmap,
            ticketingRelease
        }.AsReadOnly();
    }

    public IReadOnlyList<DocumentDto> GetDocumentsByProductId(
        int productId)
    {
        return _documents
            .Where(document => document.ProductId == productId)
            .Select(DocumentMapper.ToDto)
            .ToList()
            .AsReadOnly();
    }

    public DocumentDto? GetDocumentById(
        int productId,
        int documentId)
    {
        var document = _documents.FirstOrDefault(
            document =>
                document.ProductId == productId &&
                document.Id == documentId
        );

        if (document is null)
        {
            return null;
        }

        return DocumentMapper.ToDto(document);
    }
}