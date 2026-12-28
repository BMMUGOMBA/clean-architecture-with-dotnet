using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Renoir.Domain.Documents;
using Renoir.Persistence.Data;
using Renoir.Persistence.Models;
using Xunit;

namespace Renoir.Application.Tests;

public class RenoirDbContextTests
{
    [Fact]
    public void Database_CanSaveAndRetrieveDocument()
    {
        using var connection =
            new SqliteConnection("Data Source=:memory:");

        connection.Open();

        var options =
            new DbContextOptionsBuilder<RenoirDbContext>()
                .UseSqlite(connection)
                .Options;

        using (var context = new RenoirDbContext(options))
        {
            context.Database.EnsureCreated();

            context.Documents.Add(new DocumentRow
            {
                Id = 1,
                ProductId = 1,
                Title = "Merchant Portal",
                Type = DocumentType.ReleaseNote,
                Status = DocumentStatus.Draft,
                ReleaseDate = new DateOnly(2027, 1, 15)
            });

            context.SaveChanges();
        }

        using var readContext = new RenoirDbContext(options);

        var result = readContext.Documents.Single();

        Assert.Equal(1, result.Id);
        Assert.Equal("Merchant Portal", result.Title);
    }

    [Fact]
    public void Database_CanSaveDocumentWithItems()
    {
        using var connection =
            new SqliteConnection("Data Source=:memory:");

        connection.Open();

        var options =
            new DbContextOptionsBuilder<RenoirDbContext>()
                .UseSqlite(connection)
                .Options;

        using var context = new RenoirDbContext(options);

        context.Database.EnsureCreated();

        var document = new DocumentRow
        {
            Id = 1,
            ProductId = 1,
            Title = "Merchant Portal",
            Type = DocumentType.ReleaseNote,
            Status = DocumentStatus.Draft,
            ReleaseDate = new DateOnly(2027, 1, 15),

            Items = new List<DocumentItemRow>
            {
                new()
                {
                    Id = 1,
                    DocumentId = 1,
                    Type = DocumentItemType.BugFix,
                    Description = "Fixed login issue.",
                    Position = 0
                }
            }
        };

        context.Documents.Add(document);
        context.SaveChanges();

        using var readContext = new RenoirDbContext(options);

        var result = readContext.Documents
            .Include(document => document.Items)
            .Single();

        var item = Assert.Single(result.Items);

        Assert.Equal(1, item.DocumentId);
        Assert.Equal("Fixed login issue.", item.Description);

        Assert.Equal(
            DocumentItemType.BugFix,
            item.Type
        );
    }
}