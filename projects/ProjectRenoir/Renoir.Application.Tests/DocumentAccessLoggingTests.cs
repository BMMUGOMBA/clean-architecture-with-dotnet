using Microsoft.Extensions.Logging;
using Renoir.Application.Services;
using Renoir.Application.Tests.TestDoubles;
using Renoir.Domain.AccessControl;
using Xunit;

namespace Renoir.Application.Tests;

public class DocumentAccessLoggingTests
{
    [Fact]
    public void GetDocumentsForUser_Authorized_LogsInformation()
    {
        // Arrange
        var membership = new ProductMembership(
            "USER-001",
            1,
            ProductRole.Owner
        );

        var membershipStore =
            new StubProductMembershipStore(membership);

        var documentService =
            new DemoDocumentCatalogService();

        var logger =
            new RecordingLogger<DocumentAccessService>();

        var service = new DocumentAccessService(
            membershipStore,
            new PermissionEvaluationService(),
            documentService,
            logger: logger
        );

        // Act
        var result = service.GetDocumentsForUser(
            "USER-001",
            1
        );

        // Assert
        Assert.True(result.IsAllowed);

        Assert.Contains(
            logger.Entries,
            entry =>
                entry.Level == LogLevel.Information &&
                entry.Message ==
                    "Retrieved 2 documents for product 1"
        );
    }

    [Fact]
    public void GetDocumentsForUser_Unauthorized_LogsWarning()
    {
        // Arrange
        var membershipStore =
            new StubProductMembershipStore(null);

        var documentService =
            new SpyDocumentCatalogService();

        var logger =
            new RecordingLogger<DocumentAccessService>();

        var service = new DocumentAccessService(
            membershipStore,
            new PermissionEvaluationService(),
            documentService,
            logger: logger
        );

        // Act
        var result = service.GetDocumentsForUser(
            "USER-999",
            1
        );

        // Assert
        Assert.False(result.IsAllowed);

        Assert.Contains(
            logger.Entries,
            entry =>
                entry.Level == LogLevel.Warning &&
                entry.Message ==
                    "Document access denied for product 1"
        );

        Assert.DoesNotContain(
            logger.Entries,
            entry => entry.Level == LogLevel.Information
        );

        Assert.Equal(0, documentService.CallCount);
    }
}