using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Renoir.Domain.Documents;
using Renoir.Persistence.Data;
using Renoir.Persistence.Repositories;
using Xunit;

namespace Renoir.Application.Tests;

public class EfUnitOfWorkTests
{
    [Fact]
    public void Execute_MultipleSaves_CommitsAllDocuments()
    {
        // Arrange
        using var connection =
            new SqliteConnection("Data Source=:memory:");

        connection.Open();

        var options =
            new DbContextOptionsBuilder<RenoirDbContext>()
                .UseSqlite(connection)
                .Options;

        using var context = new RenoirDbContext(options);

        context.Database.EnsureCreated();

        var repository = new EfDocumentRepository(context);
        var unitOfWork = new EfUnitOfWork(context);

        var document1 = CreateDocument(1);
        var document2 = CreateDocument(2);

        // Act
        unitOfWork.Execute(() =>
        {
            repository.Save(document1);
            repository.Save(document2);
        });

        // Assert
        using var readContext =
            new RenoirDbContext(options);

        Assert.Equal(2, readContext.Documents.Count());
    }

    [Fact]
    public void Execute_OperationFails_RollsBackChanges()
    {
        // Arrange
        using var connection =
            new SqliteConnection("Data Source=:memory:");

        connection.Open();

        var options =
            new DbContextOptionsBuilder<RenoirDbContext>()
                .UseSqlite(connection)
                .Options;

        using var context = new RenoirDbContext(options);

        context.Database.EnsureCreated();

        var repository = new EfDocumentRepository(context);
        var unitOfWork = new EfUnitOfWork(context);

        var document = CreateDocument(1);

        // Act
        Assert.Throws<InvalidOperationException>(() =>
        {
            unitOfWork.Execute(() =>
            {
                repository.Save(document);

                throw new InvalidOperationException(
                    "Simulated operation failure."
                );
            });
        });

        // Assert
        using var readContext =
            new RenoirDbContext(options);

        Assert.Empty(readContext.Documents.ToList());
        Assert.Empty(context.ChangeTracker.Entries());
    }

    [Fact]
    public void Execute_Rollback_PreservesPreviouslySavedData()
    {
        // Arrange
        using var connection =
            new SqliteConnection("Data Source=:memory:");

        connection.Open();

        var options =
            new DbContextOptionsBuilder<RenoirDbContext>()
                .UseSqlite(connection)
                .Options;

        using var context = new RenoirDbContext(options);

        context.Database.EnsureCreated();

        var repository = new EfDocumentRepository(context);
        var unitOfWork = new EfUnitOfWork(context);

        repository.Save(CreateDocument(1));

        // Act
        Assert.Throws<InvalidOperationException>(() =>
        {
            unitOfWork.Execute(() =>
            {
                repository.Save(CreateDocument(2));

                throw new InvalidOperationException(
                    "Simulated failure."
                );
            });
        });

        // Assert
        using var readContext =
            new RenoirDbContext(options);

        var document = Assert.Single(
            readContext.Documents.ToList()
        );

        Assert.Equal(1, document.Id);
    }

    private static Document CreateDocument(int id)
    {
        return Document.CreateDraft(
            id,
            1,
            new DocumentTitle($"Release Note {id}"),
            DocumentType.ReleaseNote,
            new DateOnly(2026, 12, 28)
        );
    }
}