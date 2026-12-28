using Renoir.Domain.Documents;
using Renoir.Persistence.Repositories;
using Xunit;

namespace Renoir.Application.Tests;

public class JsonDocumentRepositoryTests : IDisposable
{
    private readonly string _directory = Path.Combine(
        Path.GetTempPath(),
        "RenoirTests",
        Guid.NewGuid().ToString()
    );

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
    public void Save_NewRepository_CanRetrieveDocument()
    {
        var repository =
            new JsonDocumentRepository(_directory);

        var document = CreateDocument();

        repository.Save(document);

        var newRepository =
            new JsonDocumentRepository(_directory);

        var result = newRepository.FindById(1, 1);

        Assert.NotNull(result);
        Assert.NotSame(document, result);

        Assert.Equal(
            document.Title.Value,
            result.Title.Value
        );

        Assert.Single(result.Items);
    }

    [Fact]
    public void FindById_PublishedDocument_RestoresStatus()
    {
        var repository =
            new JsonDocumentRepository(_directory);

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
    public void FindById_ArchivedDocument_RestoresStatus()
    {
        var repository =
            new JsonDocumentRepository(_directory);

        var document = CreateDocument();

        document.Publish();
        document.Archive();

        repository.Save(document);

        var result = repository.FindById(1, 1);

        Assert.NotNull(result);

        Assert.Equal(
            DocumentStatus.Archived,
            result.Status
        );

        Assert.Empty(result.DomainEvents);
    }

    [Fact]
    public void Save_UpdatedDocument_PersistsChanges()
    {
        var repository =
            new JsonDocumentRepository(_directory);

        var document = CreateDocument();

        repository.Save(document);

        document.Rename(
            new DocumentTitle("Updated Merchant Portal")
        );

        repository.Save(document);

        var result = repository.FindById(1, 1);

        Assert.NotNull(result);

        Assert.Equal(
            "Updated Merchant Portal",
            result.Title.Value
        );
    }

    [Fact]
    public void FindById_WrongProduct_ReturnsNull()
    {
        var repository =
            new JsonDocumentRepository(_directory);

        repository.Save(CreateDocument());

        Assert.Null(repository.FindById(2, 1));
    }

    [Fact]
    public void Save_ConflictingProduct_ThrowsException()
    {
        var repository =
            new JsonDocumentRepository(_directory);

        repository.Save(CreateDocument(1));

        Assert.Throws<InvalidOperationException>(
            () => repository.Save(CreateDocument(2))
        );
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(
                _directory,
                recursive: true
            );
        }
    }
}