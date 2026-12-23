using Renoir.Domain.Documents;
using Xunit;

namespace Renoir.Application.Tests;

public class DocumentTests
{
    private static Document CreateDocument()
    {
        return new Document(
            1,
            1,
            new DocumentTitle("Merchant Portal"),
            DocumentType.ReleaseNote,
            new DateOnly(2027, 1, 15)
        );
    }

    [Fact]
    public void Constructor_ValidDocument_StartsAsDraft()
    {
        // Arrange and Act
        var document = CreateDocument();

        // Assert
        Assert.Equal(1, document.Id);

        Assert.Equal(1, document.ProductId);

        Assert.Equal(
            "Merchant Portal",
            document.Title.Value
        );

        Assert.Equal(
            DocumentStatus.Draft,
            document.Status
        );
    }

    [Fact]
    public void Rename_ValidTitle_ChangesTitle()
    {
        // Arrange
        var document = CreateDocument();

        // Act
        document.Rename(
            new DocumentTitle("Merchant Portal v2.0")
        );

        // Assert
        Assert.Equal(
            "Merchant Portal v2.0",
            document.Title.Value
        );
    }

    [Fact]
    public void Reschedule_ValidDate_ChangesReleaseDate()
    {
        // Arrange
        var document = CreateDocument();

        var newDate = new DateOnly(2027, 2, 1);

        // Act
        document.Reschedule(newDate);

        // Assert
        Assert.Equal(
            newDate,
            document.ReleaseDate
        );
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(-1, 1)]
    [InlineData(1, 0)]
    [InlineData(1, -1)]
    public void Constructor_InvalidIdentity_ThrowsException(
        int id,
        int productId)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Document(
                id,
                productId,
                new DocumentTitle("Test Document"),
                DocumentType.ReleaseNote,
                new DateOnly(2027, 1, 15)
            )
        );
    }

    [Fact]
    public void Constructor_InvalidType_ThrowsException()
    {
        Assert.Throws<ArgumentException>(
            () => new Document(
                1,
                1,
                new DocumentTitle("Test Document"),
                (DocumentType)99,
                new DateOnly(2027, 1, 15)
            )
        );
    }
}