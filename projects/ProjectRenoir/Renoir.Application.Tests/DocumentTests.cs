using Renoir.Domain.Documents;
using Xunit;

namespace Renoir.Application.Tests;

public class DocumentTests
{
    private static Document CreateDocument()
    {
        return Document.CreateDraft(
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
            () => Document.CreateDraft(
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
            () => Document.CreateDraft(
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
[Fact]
public void Publish_DocumentWithItems_ChangesStatus()
{
    var document = CreateDocument();

    document.AddItem(
        1,
        DocumentItemType.BugFix,
        "Fixed login issue."
    );

    document.Publish();

    Assert.Equal(
        DocumentStatus.Published,
        document.Status
    );
}
[Fact]
public void Publish_EmptyDocument_ThrowsException()
{
    var document = CreateDocument();

    Assert.Throws<InvalidOperationException>(
        () => document.Publish()
    );

    Assert.Equal(
        DocumentStatus.Draft,
        document.Status
    );
}
[Fact]
public void Archive_PublishedDocument_ChangesStatus()
{
    var document = CreateDocument();

    document.AddItem(
        1,
        DocumentItemType.BugFix,
        "Test item."
    );

    document.Publish();

    document.Archive();

    Assert.Equal(
        DocumentStatus.Archived,
        document.Status
    );
}
[Fact]
public void Archive_DraftDocument_ThrowsException()
{
    var document = CreateDocument();

    Assert.Throws<InvalidOperationException>(
        () => document.Archive()
    );

    Assert.Equal(
        DocumentStatus.Draft,
        document.Status
    );
}
[Fact]
public void Publish_AlreadyPublished_ThrowsException()
{
    var document = CreateDocument();

    document.AddItem(
        1,
        DocumentItemType.BugFix,
        "Test item."
    );

    document.Publish();

    Assert.Throws<InvalidOperationException>(
        () => document.Publish()
    );

    Assert.Equal(
        DocumentStatus.Published,
        document.Status
    );
}
[Fact]
public void Archive_AlreadyArchived_ThrowsException()
{
    var document = CreateDocument();

    document.AddItem(
        1,
        DocumentItemType.BugFix,
        "Test item."
    );

    document.Publish();

    document.Archive();

    Assert.Throws<InvalidOperationException>(
        () => document.Archive()
    );

    Assert.Equal(
        DocumentStatus.Archived,
        document.Status
    );
}
[Theory]
[InlineData(false)]
[InlineData(true)]
public void Modify_NonDraftDocument_ThrowsException(
    bool archive)
{
    var document = CreateDocument();

    document.AddItem(
        1,
        DocumentItemType.BugFix,
        "Original item."
    );

    document.Publish();

    if (archive)
    {
        document.Archive();
    }

    Assert.Throws<InvalidOperationException>(
        () => document.Rename(
            new DocumentTitle("Changed Title")
        )
    );

    Assert.Throws<InvalidOperationException>(
        () => document.Reschedule(
            new DateOnly(2027, 6, 1)
        )
    );

    Assert.Throws<InvalidOperationException>(
        () => document.AddItem(
            2,
            DocumentItemType.NewFeature,
            "Another item."
        )
    );

    Assert.Throws<InvalidOperationException>(
        () =>
        {
            document.RemoveItem(1);
        }
    );

    Assert.Single(document.Items);

    Assert.Equal(
        "Merchant Portal",
        document.Title.Value
    );

    Assert.Equal(
        new DateOnly(2027, 1, 15),
        document.ReleaseDate
    );

    Assert.Equal(
        archive
            ? DocumentStatus.Archived
            : DocumentStatus.Published,
        document.Status
    );
}

[Fact]
public void EditItem_ExistingItem_UpdatesProperties()
{
    var document = CreateDocument();

    document.AddItem(
        1,
        DocumentItemType.BugFix,
        "Original description."
    );

    document.EditItem(
        1,
        DocumentItemType.InternalFeature,
        "Updated description."
    );

    var item = Assert.Single(document.Items);

    Assert.Equal(1, item.Id);

    Assert.Equal(
        DocumentItemType.InternalFeature,
        item.Type
    );

    Assert.Equal(
        "Updated description.",
        item.Description
    );
}
[Fact]
public void EditItem_UnknownItem_ThrowsException()
{
    var document = CreateDocument();

    Assert.Throws<InvalidOperationException>(
        () => document.EditItem(
            99,
            DocumentItemType.BugFix,
            "Updated description."
        )
    );

    Assert.Empty(document.Items);
}
[Fact]
public void EditItem_InvalidDescription_PreservesOriginalItem()
{
    var document = CreateDocument();

    document.AddItem(
        1,
        DocumentItemType.BugFix,
        "Original description."
    );

    Assert.Throws<ArgumentException>(
        () => document.EditItem(
            1,
            DocumentItemType.NewFeature,
            ""
        )
    );

    var item = Assert.Single(document.Items);

    Assert.Equal(
        "Original description.",
        item.Description
    );

    Assert.Equal(
        DocumentItemType.BugFix,
        item.Type
    );
}
[Theory]
[InlineData(false)]
[InlineData(true)]
public void EditItem_NonDraftDocument_ThrowsException(
    bool archive)
{
    var document = CreateDocument();

    document.AddItem(
        1,
        DocumentItemType.BugFix,
        "Original description."
    );

    document.Publish();

    if (archive)
    {
        document.Archive();
    }

    Assert.Throws<InvalidOperationException>(
        () => document.EditItem(
            1,
            DocumentItemType.NewFeature,
            "Updated description."
        )
    );

    var item = Assert.Single(document.Items);

    Assert.Equal(
        "Original description.",
        item.Description
    );
}
[Fact]
public void Equals_SameIdDifferentTitles_ReturnsTrue()
{
    var first = CreateDocument();

    var second = CreateDocument();

    second.Rename(
        new DocumentTitle("Different Title")
    );

    Assert.Equal(first, second);
}
[Fact]
public void Equals_DifferentIds_ReturnsFalse()
{
    var first = CreateDocument();

    var second = Document.CreateDraft(
        2,
        1,
        first.Title,
        first.Type,
        first.ReleaseDate
    );

    Assert.NotEqual(first, second);
}
[Fact]
public void Equals_Null_ReturnsFalse()
{
    var document = CreateDocument();

    Assert.False(
        document.Equals((Document?)null)
    );
}
[Fact]
public void GetHashCode_SameIdentity_ReturnsSameHash()
{
    var first = CreateDocument();

    var second = CreateDocument();

    Assert.Equal(
        first.GetHashCode(),
        second.GetHashCode()
    );
}
[Fact]
public void EqualityOperators_SameIdentity_ReturnExpectedResults()
{
    var first = CreateDocument();

    var second = CreateDocument();

    Assert.True(first == second);

    Assert.False(first != second);

    Assert.False(
        ReferenceEquals(first, second)
    );
}
[Fact]
public void HashSet_DuplicateIdentity_StoresOneDocument()
{
    var first = CreateDocument();

    var second = CreateDocument();

    var documents = new HashSet<Document>
    {
        first,
        second
    };

    Assert.Single(documents);
}

[Fact]
public void CreateReleaseNote_CreatesDraftReleaseNote()
{
    var document = Document.CreateReleaseNote(
        1,
        1,
        new DocumentTitle("Merchant Portal Release"),
        new DateOnly(2027, 1, 15)
    );

    Assert.Equal(
        DocumentType.ReleaseNote,
        document.Type
    );

    Assert.Equal(
        DocumentStatus.Draft,
        document.Status
    );
}

[Fact]
public void CreateRoadmap_CreatesDraftRoadmap()
{
    var document = Document.CreateRoadmap(
        2,
        1,
        new DocumentTitle("Merchant Portal Roadmap"),
        new DateOnly(2027, 6, 1)
    );

    Assert.Equal(
        DocumentType.Roadmap,
        document.Type
    );

    Assert.Equal(
        DocumentStatus.Draft,
        document.Status
    );
}

[Fact]
public void CreateReleaseNote_NullTitle_ThrowsException()
{
    Assert.Throws<ArgumentNullException>(
        () => Document.CreateReleaseNote(
            1,
            1,
            null!,
            new DateOnly(2027, 1, 15)
        )
    );
}
}