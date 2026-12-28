using System.Text.Json;
using Dapper;
using Microsoft.Data.Sqlite;
using Renoir.Domain.EventSourcing;

namespace Renoir.Persistence.EventSourcing;

public sealed class SqliteDocumentEventStore
{
    private readonly SqliteConnection _connection;

    public SqliteDocumentEventStore(
        SqliteConnection connection)
    {
        _connection = connection;
    }

    public void Initialize()
    {
        const string sql = """
            CREATE TABLE IF NOT EXISTS DocumentEvents
            (
                DocumentId INTEGER NOT NULL,
                Version INTEGER NOT NULL,
                EventType TEXT NOT NULL,
                Payload TEXT NOT NULL,

                PRIMARY KEY (DocumentId, Version)
            );
            """;

        _connection.Execute(sql);
    }

    public void Append(
        int documentId,
        int expectedVersion,
        DocumentHistoryEvent historyEvent)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(
            documentId
        );

        ArgumentOutOfRangeException.ThrowIfNegative(
            expectedVersion
        );

        ArgumentNullException.ThrowIfNull(historyEvent);

        using var transaction =
            _connection.BeginTransaction();

        const string versionSql = """
            SELECT COALESCE(MAX(Version), 0)
            FROM DocumentEvents
            WHERE DocumentId = @DocumentId;
            """;

        int currentVersion = _connection.ExecuteScalar<int>(
            versionSql,
            new { DocumentId = documentId },
            transaction
        );

        if (currentVersion != expectedVersion)
        {
            throw new InvalidOperationException(
                "Event stream version conflict."
            );
        }

        if (historyEvent is DocumentDraftRecorded created)
        {
            if (currentVersion != 0 ||
                created.DocumentId != documentId)
            {
                throw new InvalidOperationException(
                    "Invalid document creation event."
                );
            }
        }
        else if (currentVersion == 0)
        {
            throw new InvalidOperationException(
                "The document must be created first."
            );
        }

        var (eventType, payload) = Serialize(historyEvent);

        const string insertSql = """
            INSERT INTO DocumentEvents
            (
                DocumentId,
                Version,
                EventType,
                Payload
            )
            VALUES
            (
                @DocumentId,
                @Version,
                @EventType,
                @Payload
            );
            """;

        _connection.Execute(
            insertSql,
            new
            {
                DocumentId = documentId,
                Version = currentVersion + 1,
                EventType = eventType,
                Payload = payload
            },
            transaction
        );

        transaction.Commit();
    }

    public IReadOnlyList<DocumentHistoryEvent> Read(
        int documentId)
    {
        const string sql = """
            SELECT EventType, Payload
            FROM DocumentEvents
            WHERE DocumentId = @DocumentId
            ORDER BY Version;
            """;

        return _connection.Query<EventRow>(
            sql,
            new { DocumentId = documentId }
        )
        .Select(row => Deserialize(
            row.EventType,
            row.Payload
        ))
        .ToList();
    }

    private static (string Type, string Payload) Serialize(
        DocumentHistoryEvent historyEvent)
    {
        return historyEvent switch
        {
            DocumentDraftRecorded e =>
                ("draft-created", JsonSerializer.Serialize(e)),

            DocumentTitleChanged e =>
                ("title-changed", JsonSerializer.Serialize(e)),

            DocumentItemRecorded e =>
                ("item-added", JsonSerializer.Serialize(e)),

            DocumentPublicationRecorded e =>
                ("published", JsonSerializer.Serialize(e)),

            _ => throw new InvalidOperationException(
                "Unsupported event type."
            )
        };
    }

    private static DocumentHistoryEvent Deserialize(
        string eventType,
        string payload)
    {
        return eventType switch
        {
            "draft-created" =>
                DeserializeEvent<DocumentDraftRecorded>(payload),

            "title-changed" =>
                DeserializeEvent<DocumentTitleChanged>(payload),

            "item-added" =>
                DeserializeEvent<DocumentItemRecorded>(payload),

            "published" =>
                DeserializeEvent<DocumentPublicationRecorded>(
                    payload
                ),

            _ => throw new InvalidOperationException(
                "Unknown stored event type."
            )
        };
    }

    private static T DeserializeEvent<T>(string payload)
        where T : DocumentHistoryEvent
    {
        return JsonSerializer.Deserialize<T>(payload)
            ?? throw new InvalidOperationException(
                "Invalid event payload."
            );
    }

    private sealed class EventRow
    {
        public string EventType { get; set; } = string.Empty;

        public string Payload { get; set; } = string.Empty;
    }
}