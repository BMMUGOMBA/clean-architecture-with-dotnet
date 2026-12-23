using Renoir.Domain.Documents;
using Renoir.Domain.Events;
using Xunit;

namespace Renoir.Application.Tests;

public class DocumentEventsTests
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
    public void Publish_ValidDocument_RecordsPublishedEvent()
    {
        // Arrange
        var document = CreateDocument();

        document.AddItem(
            1,
            DocumentItemType.BugFix,
            "Fixed payment validation."
        );

        // Act
        document.Publish();

        // Assert
        var domainEvent = Assert.Single(
            document.DomainEvents
        );

        var publishedEvent =
            Assert.IsType<DocumentPublished>(domainEvent);

        Assert.Equal(document.Id, publishedEvent.DocumentId);

        Assert.Equal(
            document.ProductId,
            publishedEvent.ProductId
        );
    }

    [Fact]
    public void Archive_PublishedDocument_RecordsArchivedEvent()
    {
        // Arrange
        var document = CreateDocument();

        document.AddItem(
            1,
            DocumentItemType.BugFix,
            "Fixed payment validation."
        );

        document.Publish();

        // Act
        document.Archive();

        // Assert
        Assert.Collection(
            document.DomainEvents,

            first => Assert.IsType<DocumentPublished>(first),

            second =>
            {
                var archivedEvent =
                    Assert.IsType<DocumentArchived>(second);

                Assert.Equal(
                    document.Id,
                    archivedEvent.DocumentId
                );

                Assert.Equal(
                    document.ProductId,
                    archivedEvent.ProductId
                );
            }
        );
    }

    [Fact]
    public void Publish_EmptyDocument_DoesNotRecordEvent()
    {
        // Arrange
        var document = CreateDocument();

        // Act
        Assert.Throws<InvalidOperationException>(
            () => document.Publish()
        );

        // Assert
        Assert.Empty(document.DomainEvents);
        Assert.Equal(DocumentStatus.Draft, document.Status);
    }

    [Fact]
    public void Archive_DraftDocument_DoesNotRecordEvent()
    {
        // Arrange
        var document = CreateDocument();

        // Act
        Assert.Throws<InvalidOperationException>(
            () => document.Archive()
        );

        // Assert
        Assert.Empty(document.DomainEvents);
        Assert.Equal(DocumentStatus.Draft, document.Status);
    }

    [Fact]
    public void ClearDomainEvents_DoesNotChangeDocumentStatus()
    {
        // Arrange
        var document = CreateDocument();

        document.AddItem(
            1,
            DocumentItemType.BugFix,
            "Fixed payment validation."
        );

        document.Publish();

        // Act
        document.ClearDomainEvents();

        // Assert
        Assert.Empty(document.DomainEvents);

        Assert.Equal(
            DocumentStatus.Published,
            document.Status
        );
    }
}