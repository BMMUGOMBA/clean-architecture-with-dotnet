using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Renoir.Domain.Documents;
using Renoir.Persistence.Data;
using Renoir.Persistence.Queries;
using Renoir.Persistence.Repositories;
using Xunit;

namespace Renoir.Application.Tests;

public class DapperDocumentSummaryReaderTests : IDisposable
{
    private readonly SqliteConnection _connection;

    public DapperDocumentSummaryReaderTests()
    {
        _connection = new SqliteConnection(
            "Data Source=:memory:"
        );

        _connection.Open();

        var options =
            new DbContextOptionsBuilder<RenoirDbContext>()
                .UseSqlite(_connection)
                .Options;

        using var context = new RenoirDbContext(options);

        context.Database.EnsureCreated();

        var repository = new EfDocumentRepository(context);

        var firstDocument = Document.CreateReleaseNote(
            1,
            1,
            new DocumentTitle("Merchant Portal"),
            new DateOnly(2027, 1, 15)
        );

        firstDocument.AddItem(
            1,
            DocumentItemType.BugFix,
            "Fixed login issue."
        );

        firstDocument.AddItem(
            2,
            DocumentItemType.NewFeature,
            "Added reporting."
        );

        firstDocument.Publish();

        var secondDocument = Document.CreateRoadmap(
            2,
            1,
            new DocumentTitle("Merchant Roadmap"),
            new DateOnly(2027, 2, 15)
        );

        var thirdDocument = Document.CreateReleaseNote(
            3,
            2,
            new DocumentTitle("Ticketing Release"),
            new DateOnly(2027, 1, 20)
        );

        repository.Save(firstDocument);
        repository.Save(secondDocument);
        repository.Save(thirdDocument);
    }

    [Fact]
    public void GetByProductId_ReturnsMatchingDocuments()
    {
        var reader =
            new DapperDocumentSummaryReader(_connection);

        var results = reader.GetByProductId(1, 10);

        Assert.Equal(2, results.Count);

        Assert.All(
            results,
            document => Assert.Equal(
                1,
                document.ProductId
            )
        );
    }

    [Fact]
    public void GetByProductId_ReturnsCorrectItemCount()
    {
        var reader =
            new DapperDocumentSummaryReader(_connection);

        var results = reader.GetByProductId(1, 10);

        var document = results.Single(
            document => document.Id == 1
        );

        Assert.Equal(2L, document.ItemCount);
    }

    [Fact]
    public void GetByProductId_IncludesEmptyDocument()
    {
        var reader =
            new DapperDocumentSummaryReader(_connection);

        var results = reader.GetByProductId(1, 10);

        var document = results.Single(
            document => document.Id == 2
        );

        Assert.Equal(0L, document.ItemCount);
    }

    [Fact]
    public void GetByProductId_RespectsResultLimit()
    {
        var reader =
            new DapperDocumentSummaryReader(_connection);

        var results = reader.GetByProductId(1, 1);

        var document = Assert.Single(results);

        Assert.Equal(1, document.Id);
    }

    [Fact]
    public void GetByProductId_UnknownProduct_ReturnsEmpty()
    {
        var reader =
            new DapperDocumentSummaryReader(_connection);

        var results = reader.GetByProductId(999, 10);

        Assert.Empty(results);
    }

    public void Dispose()
    {
        _connection.Dispose();
    }
}