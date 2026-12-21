using Renoir.Application.DTOs;
using Renoir.Application.Mappings;
using Renoir.Domain.Documents;
using Xunit;

namespace Renoir.Application.Tests;

public class DocumentMapperTests
{
    [Fact]
    public void ToSummary_PreservesDocumentProperties()
    {
        // Arrange
        var document = new DocumentDto(
            1,
            2,
            "Test Release Note",
            DocumentType.ReleaseNote,
            DocumentStatus.Published,
            new DateOnly(2026, 12, 21),
            new List<DocumentItemDto>
            {
                new(
                    1,
                    DocumentItemType.BugFix,
                    "Fixed login issue."
                ),
                new(
                    2,
                    DocumentItemType.NewFeature,
                    "Added reporting."
                )
            }
        );

        // Act
        var summary = DocumentMapper.ToSummary(document);

        // Assert
        Assert.Equal(document.Id, summary.Id);
        Assert.Equal(document.ProductId, summary.ProductId);
        Assert.Equal(document.Title, summary.Title);
        Assert.Equal(document.Type, summary.Type);
        Assert.Equal(document.Status, summary.Status);
        Assert.Equal(document.ReleaseDate, summary.ReleaseDate);
        Assert.Equal(2, summary.ItemCount);
    }

    [Fact]
    public void ToSummary_NoItems_ReturnsZeroItemCount()
    {
        // Arrange
        var document = new DocumentDto(
            1,
            1,
            "Empty Roadmap",
            DocumentType.Roadmap,
            DocumentStatus.Draft,
            new DateOnly(2027, 1, 15),
            Array.Empty<DocumentItemDto>()
        );

        // Act
        var summary = DocumentMapper.ToSummary(document);

        // Assert
        Assert.Equal(0, summary.ItemCount);
    }
}