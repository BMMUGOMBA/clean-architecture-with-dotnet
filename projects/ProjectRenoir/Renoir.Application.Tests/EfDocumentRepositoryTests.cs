using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Renoir.Domain.Documents;
using Renoir.Persistence.Data;
using Renoir.Persistence.Repositories;
using Xunit;

namespace Renoir.Application.Tests;

public class EfDocumentRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;

    private readonly DbContextOptions<RenoirDbContext>
        _options;

    public EfDocumentRepositoryTests()
    {
        _connection = new SqliteConnection(
            "Data Source=:memory:"
        );

        _connection.Open();

        _options =
            new DbContextOptionsBuilder<RenoirDbContext>()
                .UseSqlite(_connection)
                .Options;

        using var context = new RenoirDbContext(_options);

        context.Database.EnsureCreated();
    }

    private static Document CreateDocument(
        int productId = 1)
    {
        var document = Document.CreateReleaseNote(
            1,
            productId,
            new DocumentTitle("Merchant Portal"),
            new DateOnly(2027, 1, 15)
        );

        document.AddItem(
            1,
            DocumentItemType.BugFix,
            "Fixed login issue."
        );

        return document;
    }

    [Fact]
    public void Save_ValidDocument_CanBeRetrieved()
    {
        using var context = new RenoirDbContext(_options);

        var repository = new EfDocumentRepository(context);

        var document = CreateDocument();

        repository.Save(document);

        using var readContext =
            new RenoirDbContext(_options);

        var readRepository =
            new EfDocumentRepository(readContext);

        var result = readRepository.FindById(1, 1);

        Assert.NotNull(result);
        Assert.NotSame(document, result);

        Assert.Equal(
            "Merchant Portal",
            result.Title.Value
        );

        Assert.Single(result.Items);
    }

    [Fact]
    public void Save_PublishedDocument_RestoresStatus()
    {
        using var context = new RenoirDbContext(_options);

        var repository = new EfDocumentRepository(context);

        var document = CreateDocument();

        document.Publish();

        repository.Save(document);

        var result = repository.FindById(1, 1);

        Assert.NotNull(result);

        Assert.Equal(
            DocumentStatus.Published,
            result.Status
        );

        Assert.Empty(result.DomainEvents);
    }

    [Fact]
    public void Save_RemovedAndAddedItems_SynchronizesDatabase()
    {
        using var context = new RenoirDbContext(_options);

        var repository = new EfDocumentRepository(context);

        var document = CreateDocument();

        repository.Save(document);

        document.RemoveItem(1);

        document.AddItem(
            2,
            DocumentItemType.NewFeature,
            "Added reporting."
        );

        repository.Save(document);

        using var readContext =
            new RenoirDbContext(_options);

        var readRepository =
            new EfDocumentRepository(readContext);

        var result = readRepository.FindById(1, 1);

        Assert.NotNull(result);

        var item = Assert.Single(result.Items);

        Assert.Equal(2, item.Id);

        Assert.Equal(
            "Added reporting.",
            item.Description
        );

        Assert.Single(readContext.DocumentItems);
    }

    [Fact]
    public void FindById_WrongProduct_ReturnsNull()
    {
        using var context = new RenoirDbContext(_options);

        var repository = new EfDocumentRepository(context);

        repository.Save(CreateDocument());

        Assert.Null(repository.FindById(2, 1));
    }

    [Fact]
    public void Save_ConflictingProduct_ThrowsException()
    {
        using var context = new RenoirDbContext(_options);

        var repository = new EfDocumentRepository(context);

        repository.Save(CreateDocument(1));

        Assert.Throws<InvalidOperationException>(
            () => repository.Save(CreateDocument(2))
        );
    }

    public void Dispose()
    {
        _connection.Dispose();
    }
}