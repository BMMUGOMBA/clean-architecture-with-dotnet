using Renoir.Application.Mappings;
using Renoir.Domain.Documents;
using Xunit;

namespace Renoir.Application.Tests;

public class DomainDocumentMapperTests
{
    private static Document CreateDocument()
    {
        return Document.CreateReleaseNote(
            1,
            2,
            new DocumentTitle("Merchant Portal"),
            new DateOnly(2027, 1, 15)
        );
    }

    [Fact]
    public void ToDto_ValidDocument_MapsDocumentProperties()
    {
        // Arrange
        var document = CreateDocument();

        // Act
        var dto = DocumentMapper.ToDto(document);

        // Assert
        Assert.Equal(document.Id, dto.Id);

        Assert.Equal(document.ProductId, dto.ProductId);

        Assert.Equal(document.Title.Value, dto.Title);

        Assert.Equal(document.Type, dto.Type);

        Assert.Equal(document.Status, dto.Status);

        Assert.Equal(document.ReleaseDate, dto.ReleaseDate);
    }

    [Fact]
    public void ToDto_DocumentWithItems_MapsAllItems()
    {
        // Arrange
        var document = CreateDocument();

        document.AddItem(
            1,
            DocumentItemType.BugFix,
            "Fixed login issue."
        );

        document.AddItem(
            2,
            DocumentItemType.NewFeature,
            "Added reporting."
        );

        // Act
        var dto = DocumentMapper.ToDto(document);

        // Assert
        Assert.Equal(2, dto.Items.Count);

        Assert.Equal(1, dto.Items[0].Id);

        Assert.Equal(
            DocumentItemType.BugFix,
            dto.Items[0].Type
        );

        Assert.Equal(
            "Fixed login issue.",
            dto.Items[0].Description
        );
    }

    [Fact]
    public void ToDto_PublishedDocument_MapsPublishedStatus()
    {
        // Arrange
        var document = CreateDocument();

        document.AddItem(
            1,
            DocumentItemType.BugFix,
            "Fixed login issue."
        );

        document.Publish();

        // Act
        var dto = DocumentMapper.ToDto(document);

        // Assert
        Assert.Equal(
            DocumentStatus.Published,
            dto.Status
        );
    }
}