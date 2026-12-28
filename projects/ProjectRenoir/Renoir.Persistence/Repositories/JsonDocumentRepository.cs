using System.Text.Json;
using Renoir.Domain.Documents;
using Renoir.Persistence.Models;

namespace Renoir.Persistence.Repositories;

public sealed class JsonDocumentRepository
    : IDocumentRepository
{
    private readonly string _directory;

    private static readonly JsonSerializerOptions Options =
        new()
        {
            WriteIndented = true
        };

    public JsonDocumentRepository(string directory)
    {
        _directory = Path.GetFullPath(directory);

        Directory.CreateDirectory(_directory);
    }

    private string GetFilePath(int documentId)
    {
        return Path.Combine(
            _directory,
            $"document-{documentId}.json"
        );
    }

    private StoredDocument? ReadStoredDocument(
        int documentId)
    {
        string path = GetFilePath(documentId);

        if (!File.Exists(path))
        {
            return null;
        }

        string json = File.ReadAllText(path);

        var stored = JsonSerializer.Deserialize<StoredDocument>(
            json,
            Options
        );

        if (stored is null || stored.Id != documentId)
        {
            throw new InvalidDataException(
                "Invalid stored document."
            );
        }

        return stored;
    }

    public Document? FindById(
        int productId,
        int documentId)
    {
        var stored = ReadStoredDocument(documentId);

        if (stored is null ||
            stored.ProductId != productId)
        {
            return null;
        }

        return Rehydrate(stored);
    }

    public void Save(Document document)
    {
        ArgumentNullException.ThrowIfNull(document);

        var existing = ReadStoredDocument(document.Id);

        if (existing is not null &&
            existing.ProductId != document.ProductId)
        {
            throw new InvalidOperationException(
                "The document ID belongs to another product."
            );
        }

        var stored = new StoredDocument(
            document.Id,
            document.ProductId,
            document.Title.Value,
            document.Type,
            document.Status,
            document.ReleaseDate,
            document.Items
                .Select(item => new StoredDocumentItem(
                    item.Id,
                    item.Type,
                    item.Description
                ))
                .ToList()
        );

        string json = JsonSerializer.Serialize(
            stored,
            Options
        );

        string path = GetFilePath(document.Id);
        string temporaryPath = path + "." + Guid.NewGuid() + ".tmp";

        try
        {
            File.WriteAllText(temporaryPath, json);

            File.Move(
                temporaryPath,
                path,
                overwrite: true
            );
        }
        finally
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
    }

    private static Document Rehydrate(
        StoredDocument stored)
    {
        var document = Document.CreateDraft(
            stored.Id,
            stored.ProductId,
            new DocumentTitle(stored.Title),
            stored.Type,
            stored.ReleaseDate
        );

        foreach (var item in stored.Items)
        {
            document.AddItem(
                item.Id,
                item.Type,
                item.Description
            );
        }

        switch (stored.Status)
        {
            case DocumentStatus.Draft:
                break;

            case DocumentStatus.Published:
                document.Publish();
                break;

            case DocumentStatus.Archived:
                document.Publish();
                document.Archive();
                break;

            default:
                throw new InvalidDataException(
                    "Unknown stored document status."
                );
        }

        document.ClearDomainEvents();

        return document;
    }
}