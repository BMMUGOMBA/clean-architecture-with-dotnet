using Microsoft.EntityFrameworkCore;
using Renoir.Domain.Documents;
using Renoir.Persistence.Data;
using Renoir.Persistence.Models;

namespace Renoir.Persistence.Repositories;

public sealed class EfDocumentRepository
    : IDocumentRepository
{
    private readonly RenoirDbContext _context;

    public EfDocumentRepository(
        RenoirDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        _context = context;
    }

    public Document? FindById(
        int productId,
        int documentId)
    {
        var row = _context.Documents
            .AsNoTracking()
            .Include(document => document.Items)
            .SingleOrDefault(document =>
                document.Id == documentId &&
                document.ProductId == productId
            );

        return row is null
            ? null
            : Rehydrate(row);
    }

    public void Save(Document document)
    {
        ArgumentNullException.ThrowIfNull(document);

        var row = _context.Documents
            .Include(existing => existing.Items)
            .SingleOrDefault(existing =>
                existing.Id == document.Id
            );

        if (row is not null &&
            row.ProductId != document.ProductId)
        {
            throw new InvalidOperationException(
                "The document ID belongs to another product."
            );
        }

        if (row is null)
        {
            row = new DocumentRow
            {
                Id = document.Id,
                ProductId = document.ProductId
            };

            _context.Documents.Add(row);
        }

        row.Title = document.Title.Value;
        row.Type = document.Type;
        row.Status = document.Status;
        row.ReleaseDate = document.ReleaseDate;

        SynchronizeItems(row, document);

        _context.SaveChanges();
    }

    private void SynchronizeItems(
        DocumentRow row,
        Document document)
    {
        var domainItemIds = document.Items
            .Select(item => item.Id)
            .ToHashSet();

        var removedItems = row.Items
            .Where(item => !domainItemIds.Contains(item.Id))
            .ToList();

        foreach (var removedItem in removedItems)
        {
            row.Items.Remove(removedItem);

            _context.DocumentItems.Remove(removedItem);
        }

        for (int position = 0;
             position < document.Items.Count;
             position++)
        {
            var domainItem = document.Items[position];

            var existingItem = row.Items
                .SingleOrDefault(item =>
                    item.Id == domainItem.Id
                );

            if (existingItem is null)
            {
                existingItem = new DocumentItemRow
                {
                    Id = domainItem.Id,
                    DocumentId = document.Id
                };

                row.Items.Add(existingItem);
            }

            existingItem.Type = domainItem.Type;

            existingItem.Description =
                domainItem.Description;

            existingItem.Position = position;
        }
    }

    private static Document Rehydrate(DocumentRow row)
    {
        var document = Document.CreateDraft(
            row.Id,
            row.ProductId,
            new DocumentTitle(row.Title),
            row.Type,
            row.ReleaseDate
        );

        foreach (var item in row.Items
            .OrderBy(item => item.Position)
            .ThenBy(item => item.Id))
        {
            document.AddItem(
                item.Id,
                item.Type,
                item.Description
            );
        }

        switch (row.Status)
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
                    "Unknown document status."
                );
        }

        document.ClearDomainEvents();

        return document;
    }
}