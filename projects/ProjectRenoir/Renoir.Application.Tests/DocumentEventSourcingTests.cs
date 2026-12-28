using Microsoft.Data.Sqlite;
using Renoir.Domain.Documents;
using Renoir.Domain.EventSourcing;
using Renoir.Persistence.EventSourcing;
using Xunit;

namespace Renoir.Application.Tests;

public class DocumentEventSourcingTests : IDisposable
{
    private readonly SqliteConnection _connection;

    private readonly SqliteDocumentEventStore _store;

    public DocumentEventSourcingTests()
    {
        _connection = new SqliteConnection(
            "Data Source=:memory:"
        );

        _connection.Open();

        _store = new SqliteDocumentEventStore(
            _connection
        );

        _store.Initialize();
    }

    [Fact]
    public void Replay_ReconstructsPublishedDocument()
    {
        // Arrange
        _store.Append(1, 0, CreateDraftEvent(1));

        _store.Append(
            1,
            1,
            new DocumentTitleChanged(
                "Updated Release Note"
            )
        );

        _store.Append(
            1,
            2,
            new DocumentItemRecorded(
                1,
                DocumentItemType.BugFix,
                "Fixed login issue."
            )
        );

        _store.Append(
            1,
            3,
            new DocumentPublicationRecorded()
        );

        // Act
        var history = _store.Read(1);

        var document = DocumentEventReplayer.Replay(
            history
        );

        // Assert
        Assert.Equal(4, history.Count);

        Assert.Equal(
            "Updated Release Note",
            document.Title.Value
        );

        Assert.Equal(
            DocumentStatus.Published,
            document.Status
        );

        Assert.Single(document.Items);

        Assert.Empty(document.DomainEvents);
    }

    [Fact]
    public void Append_StaleVersion_RejectsOperation()
    {
        // Arrange
        _store.Append(1, 0, CreateDraftEvent(1));

        _store.Append(
            1,
            1,
            new DocumentTitleChanged("Version A")
        );

        // Act
        Assert.Throws<InvalidOperationException>(() =>
            _store.Append(
                1,
                1,
                new DocumentTitleChanged("Version B")
            )
        );

        // Assert
        var history = _store.Read(1);

        Assert.Equal(2, history.Count);

        var document = DocumentEventReplayer.Replay(
            history
        );

        Assert.Equal(
            "Version A",
            document.Title.Value
        );
    }

    [Fact]
    public void Read_SeparatesDocumentEventStreams()
    {
        // Arrange
        _store.Append(1, 0, CreateDraftEvent(1));

        _store.Append(2, 0, CreateDraftEvent(2));

        _store.Append(
            1,
            1,
            new DocumentTitleChanged("Document One")
        );

        // Act
        var firstHistory = _store.Read(1);

        var secondHistory = _store.Read(2);

        // Assert
        Assert.Equal(2, firstHistory.Count);

        Assert.Single(secondHistory);
    }

    [Fact]
    public void Replay_EmptyHistory_ThrowsException()
    {
        var history = _store.Read(999);

        Assert.Throws<InvalidOperationException>(() =>
            DocumentEventReplayer.Replay(history)
        );
    }

    private static DocumentDraftRecorded CreateDraftEvent(
        int documentId)
    {
        return new DocumentDraftRecorded(
            documentId,
            1,
            $"Release Note {documentId}",
            DocumentType.ReleaseNote,
            new DateOnly(2026, 12, 28)
        );
    }

    public void Dispose()
    {
        _connection.Dispose();
    }
}