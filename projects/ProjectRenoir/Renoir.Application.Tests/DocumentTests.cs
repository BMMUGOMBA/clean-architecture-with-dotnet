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

    [Fact]
public void AddItem_ValidItem_AddsToDocument()
{
    var document = CreateDocument();

    document.AddItem(
        1,
        DocumentItemType.BugFix,
        "Fixed login issue."
    );

    var item = Assert.Single(document.Items);

    Assert.Equal(1, item.Id);

    Assert.Equal(
        DocumentItemType.BugFix,
        item.Type
    );

    Assert.Equal(
        "Fixed login issue.",
        item.Description
    );
}

[Fact]
public void AddItem_DuplicateId_ThrowsException()
{
    var document = CreateDocument();

    document.AddItem(
        1,
        DocumentItemType.BugFix,
        "First item."
    );

    Assert.Throws<InvalidOperationException>(
        () => document.AddItem(
            1,
            DocumentItemType.NewFeature,
            "Duplicate item."
        )
    );

    Assert.Single(document.Items);
}

[Fact]
public void AddItem_InvalidId_ThrowsException()
{
    var document = CreateDocument();

    Assert.Throws<ArgumentOutOfRangeException>(
        () => document.AddItem(
            0,
            DocumentItemType.BugFix,
            "Test item."
        )
    );

    Assert.Empty(document.Items);
}
[Theory]
[InlineData("")]
[InlineData("   ")]
public void AddItem_EmptyDescription_ThrowsException(
    string description)
{
    var document = CreateDocument();

    Assert.Throws<ArgumentException>(
        () => document.AddItem(
            1,
            DocumentItemType.BugFix,
            description
        )
    );

    Assert.Empty(document.Items);
}
[Fact]
public void AddItem_InvalidType_ThrowsException()
{
    var document = CreateDocument();

    Assert.Throws<ArgumentException>(
        () => document.AddItem(
            1,
            (DocumentItemType)99,
            "Test item."
        )
    );

    Assert.Empty(document.Items);
}
[Fact]
public void RemoveItem_ExistingItem_ReturnsTrue()
{
    var document = CreateDocument();

    document.AddItem(
        1,
        DocumentItemType.BugFix,
        "Test item."
    );

    bool result = document.RemoveItem(1);

    Assert.True(result);

    Assert.Empty(document.Items);
}
[Fact]
public void RemoveItem_UnknownItem_ReturnsFalse()
{
    var document = CreateDocument();

    bool result = document.RemoveItem(99);

    Assert.False(result);
}
}