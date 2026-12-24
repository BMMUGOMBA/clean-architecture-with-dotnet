using Renoir.Application.Features.Documents;
using Renoir.Application.Queries;
using Renoir.Application.Services;
using Renoir.Application.Tests.TestDoubles;
using Renoir.Domain.AccessControl;
using Xunit;

namespace Renoir.Application.Tests;

public class GetDocumentSummariesEndpointTests
{
    [Fact]
    public void Execute_AuthorizedUser_ReturnsDocumentSummaries()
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

        var accessService = new DocumentAccessService(
            membershipStore,
            new PermissionEvaluationService(),
            documentService
        );

        var endpoint = new GetDocumentSummariesEndpoint(
            accessService
        );

        var request = new DocumentListQuery(1);

        // Act
        var result = endpoint.Execute(
            "USER-001",
            request
        );

        // Assert
        Assert.True(result.IsAllowed);

        Assert.Equal(2, result.Documents.Count);

        Assert.All(
            result.Documents,
            document => Assert.Equal(1, document.ProductId)
        );

        Assert.Contains(
            result.Documents,
            document => document.Id == 1 &&
                        document.ItemCount == 2
        );
    }

    [Fact]
    public void Execute_UnauthorizedUser_DeniesAccess()
    {
        // Arrange
        var membershipStore =
            new StubProductMembershipStore(null);

        var documentService =
            new SpyDocumentCatalogService();

        var accessService = new DocumentAccessService(
            membershipStore,
            new PermissionEvaluationService(),
            documentService
        );

        var endpoint = new GetDocumentSummariesEndpoint(
            accessService
        );

        var request = new DocumentListQuery(1);

        // Act
        var result = endpoint.Execute(
            "USER-999",
            request
        );

        // Assert
        Assert.False(result.IsAllowed);

        Assert.Empty(result.Documents);

        Assert.Equal(0, documentService.CallCount);
    }
}