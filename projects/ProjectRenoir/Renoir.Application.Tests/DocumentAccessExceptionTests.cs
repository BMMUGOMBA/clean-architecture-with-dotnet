using Renoir.Application.Exceptions;
using Renoir.Application.Services;
using Renoir.Application.Tests.TestDoubles;
using Renoir.Domain.AccessControl;
using Xunit;

namespace Renoir.Application.Tests;

public class DocumentAccessExceptionTests
{
    [Fact]
    public void GetDocumentsForUser_StorageTimeout_ThrowsCustomException()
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
            new UnavailableDocumentCatalogService();

        var service = new DocumentAccessService(
            membershipStore,
            new PermissionEvaluationService(),
            documentService
        );

        // Act
        var exception =
            Assert.Throws<DocumentCatalogUnavailableException>(
                () => service.GetDocumentsForUser(
                    "USER-001",
                    1
                )
            );

        // Assert
        Assert.Equal(
            "The document catalogue is temporarily unavailable.",
            exception.Message
        );

        Assert.IsType<TimeoutException>(
            exception.InnerException
        );

        Assert.Equal(1, documentService.CallCount);
    }

    [Fact]
    public void GetDocumentsForUser_Unauthorized_DoesNotAccessUnavailableStorage()
    {
        // Arrange
        var membershipStore =
            new StubProductMembershipStore(null);

        var documentService =
            new UnavailableDocumentCatalogService();

        var service = new DocumentAccessService(
            membershipStore,
            new PermissionEvaluationService(),
            documentService
        );

        // Act
        var result = service.GetDocumentsForUser(
            "USER-999",
            1
        );

        // Assert
        Assert.False(result.IsAllowed);

        Assert.Empty(result.Documents);

        Assert.Equal(0, documentService.CallCount);
    }
}