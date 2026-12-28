using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Renoir.Application.Commands;
using Renoir.Application.Features.Documents;
using Renoir.Application.Tests.TestDoubles;
using Renoir.Domain.AccessControl;
using Renoir.Domain.Documents;
using Renoir.Domain.Services;
using Renoir.Persistence.Data;
using Renoir.Persistence.Queries;
using Renoir.Persistence.Repositories;
using Renoir.Application.Modules.AccessControl;
using Xunit;

namespace Renoir.Application.Tests;

public class DocumentCqrsTests : IDisposable
{
    private readonly SqliteConnection _connection;

    private readonly RenoirDbContext _context;

    private readonly EfDocumentRepository _repository;

    private readonly DapperDocumentSummaryReader _reader;

    public DocumentCqrsTests()
    {
        _connection = new SqliteConnection(
            "Data Source=:memory:"
        );

        _connection.Open();

        var options =
            new DbContextOptionsBuilder<RenoirDbContext>()
                .UseSqlite(_connection)
                .Options;

        _context = new RenoirDbContext(options);

        _context.Database.EnsureCreated();

        _repository = new EfDocumentRepository(_context);

        _reader = new DapperDocumentSummaryReader(
            _connection
        );

        var document = Document.CreateDraft(
            1,
            1,
            new DocumentTitle("Original Release Note"),
            DocumentType.ReleaseNote,
            new DateOnly(2026, 12, 28)
        );

        _repository.Save(document);
    }

    [Fact]
    public void RenameCommand_UpdatesDapperReadModel()
    {
        // Arrange
        var membership = new ProductMembership(
            "USER-001",
            1,
            ProductRole.Owner
        );

        var accessModule = new ProductAccessModule(
    new StubProductMembershipStore(membership),
    new ProductPermissionPolicy()
);

var handler = new RenameDocumentCommandHandler(
    _repository,
    accessModule
);
        var command = new RenameDocumentCommand(
            "USER-001",
            1,
            1,
            "Updated Release Note"
        );

        // Act
        var result = handler.Handle(command);

        var summaries = _reader.GetByProductId(1, 10);

        // Assert
        Assert.Equal(
            RenameDocumentResult.Success,
            result
        );

        var summary = Assert.Single(summaries);

        Assert.Equal(
            "Updated Release Note",
            summary.Title
        );
    }

    [Fact]
    public void RenameCommand_ViewerCannotRenameDocument()
    {
        // Arrange
        var membership = new ProductMembership(
            "USER-001",
            1,
            ProductRole.Viewer
        );

        var accessModule = new ProductAccessModule(
    new StubProductMembershipStore(membership),
    new ProductPermissionPolicy()
);

var handler = new RenameDocumentCommandHandler(
    _repository,
    accessModule
);

        var command = new RenameDocumentCommand(
            "USER-001",
            1,
            1,
            "Unauthorized Title"
        );

        // Act
        var result = handler.Handle(command);

        var summaries = _reader.GetByProductId(1, 10);

        // Assert
        Assert.Equal(
            RenameDocumentResult.AccessDenied,
            result
        );

        var summary = Assert.Single(summaries);

        Assert.Equal(
            "Original Release Note",
            summary.Title
        );
    }

    [Fact]
    public void RenameCommand_MissingDocument_ReturnsNotFound()
    {
        // Arrange
        var membership = new ProductMembership(
            "USER-001",
            1,
            ProductRole.Owner
        );

        var accessModule = new ProductAccessModule(
    new StubProductMembershipStore(membership),
    new ProductPermissionPolicy()
);

var handler = new RenameDocumentCommandHandler(
    _repository,
    accessModule
);

        var command = new RenameDocumentCommand(
            "USER-001",
            1,
            999,
            "Updated Title"
        );

        // Act
        var result = handler.Handle(command);

        // Assert
        Assert.Equal(
            RenameDocumentResult.NotFound,
            result
        );
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}