using Renoir.Application.DTOs;
using Renoir.Application.Services;
using Renoir.Application.Tests.TestDoubles;
using Renoir.Domain.AccessControl;
using Renoir.Domain.Documents;
using Renoir.Application.Queries;
using Renoir.Application.Settings;

using Xunit;

namespace Renoir.Application.Tests;

public class DocumentAccessServiceTests
{
    [Fact]
    public void GetDocumentsForUser_ValidPermission_ReturnsDocuments()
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
            new SpyDocumentCatalogService();

        documentService.Documents = new List<DocumentDto>
        {
            new(
                1,
                1,
                "Test Release Note",
                DocumentType.ReleaseNote,
                DocumentStatus.Published,
                new DateOnly(2026, 12, 21),
                Array.Empty<DocumentItemDto>()
            )
        };

        var service = new DocumentAccessService(
            membershipStore,
            new PermissionEvaluationService(),
            documentService
        );

        // Act
        var result = service.GetDocumentsForUser(
            "USER-001",
            1
        );

        // Assert
        Assert.True(result.IsAllowed);

        Assert.Single(result.Documents);

        Assert.Equal(1, documentService.CallCount);

        Assert.Equal(1, documentService.LastRequestedProductId);
    }
    //Test denied permission
    [Fact]
public void GetDocumentsForUser_DeniedRead_DoesNotRetrieveDocuments()
{
    // Arrange
    var membership = new ProductMembership(
        "USER-001",
        1,
        ProductRole.Owner,
        DeniedPermissions: ProductPermission.Read
    );

    var membershipStore =
        new StubProductMembershipStore(membership);

    var documentService =
        new SpyDocumentCatalogService();

    var service = new DocumentAccessService(
        membershipStore,
        new PermissionEvaluationService(),
        documentService
    );

    // Act
    var result = service.GetDocumentsForUser(
        "USER-001",
        1
    );

    // Assert
    Assert.False(result.IsAllowed);

    Assert.Empty(result.Documents);

    Assert.Equal(0, documentService.CallCount);

    Assert.Null(documentService.LastRequestedProductId);
}
//Test missing membership

[Fact]
public void GetDocumentsForUser_NoMembership_ReturnsDenied()
{
    // Arrange
    var membershipStore =
        new StubProductMembershipStore(null);

    var documentService =
        new SpyDocumentCatalogService();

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
//Test membership belonging to another product
[Fact]
public void GetDocumentsForUser_WrongProduct_ReturnsDenied()
{
    // Arrange
    var membership = new ProductMembership(
        "USER-001",
        2,
        ProductRole.Owner
    );

    var membershipStore =
        new StubProductMembershipStore(membership);

    var documentService =
        new SpyDocumentCatalogService();

    var service = new DocumentAccessService(
        membershipStore,
        new PermissionEvaluationService(),
        documentService
    );

    // Act
    var result = service.GetDocumentsForUser(
        "USER-001",
        1
    );

    // Assert
    Assert.False(result.IsAllowed);

    Assert.Empty(result.Documents);

    Assert.Equal(0, documentService.CallCount);
}
//Test authorized access with no documents
[Fact]
public void GetDocumentsForUser_NoDocuments_ReturnsAllowedEmptyResult()
{
    // Arrange
    var membership = new ProductMembership(
        "USER-001",
        1,
        ProductRole.Viewer
    );

    var membershipStore =
        new StubProductMembershipStore(membership);

    var documentService =
        new SpyDocumentCatalogService();

    var service = new DocumentAccessService(
        membershipStore,
        new PermissionEvaluationService(),
        documentService
    );

    // Act
    var result = service.GetDocumentsForUser(
        "USER-001",
        1
    );

    // Assert
    Assert.True(result.IsAllowed);

    Assert.Empty(result.Documents);

    Assert.Equal(1, documentService.CallCount);
}

[Fact]
public void GetDocumentSummariesForUser_Authorized_ReturnsSummaries()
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

    var service = new DocumentAccessService(
        membershipStore,
        new PermissionEvaluationService(),
        documentService
    );

    var query = new DocumentListQuery(1);

    // Act
    var result = service.GetDocumentSummariesForUser(
        "USER-001",
        query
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
//Test unauthorized summary retrieval
[Fact]
public void GetDocumentSummariesForUser_Unauthorized_ReturnsDenied()
{
    // Arrange
    var membershipStore =
        new StubProductMembershipStore(null);

    var documentService =
        new SpyDocumentCatalogService();

    var service = new DocumentAccessService(
        membershipStore,
        new PermissionEvaluationService(),
        documentService
    );

    var query = new DocumentListQuery(1);

    // Act
    var result = service.GetDocumentSummariesForUser(
        "USER-999",
        query
    );

    // Assert
    Assert.False(result.IsAllowed);

    Assert.Empty(result.Documents);

    Assert.Equal(0, documentService.CallCount);
}
///Test an authorized empty collection
/// 
[Fact]
public void GetDocumentSummariesForUser_NoDocuments_ReturnsEmpty()
{
    // Arrange
    var membership = new ProductMembership(
        "USER-001",
        1,
        ProductRole.Viewer
    );

    var membershipStore =
        new StubProductMembershipStore(membership);

    var documentService =
        new SpyDocumentCatalogService();

    var service = new DocumentAccessService(
        membershipStore,
        new PermissionEvaluationService(),
        documentService
    );

    var query = new DocumentListQuery(1);

    // Act
    var result = service.GetDocumentSummariesForUser(
        "USER-001",
        query
    );

    // Assert
    Assert.True(result.IsAllowed);

    Assert.Empty(result.Documents);

    Assert.Equal(1, documentService.CallCount);
}
//Test our configurable behaviour
[Fact]
public void GetDocumentSummariesForUser_RespectsConfiguredLimit()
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

    var settings = new DocumentQuerySettings
    {
        MaxSummaryResults = 1
    };

    var service = new DocumentAccessService(
        membershipStore,
        new PermissionEvaluationService(),
        documentService,
        settings
    );

    var query = new DocumentListQuery(1);

    // Act
    var result = service.GetDocumentSummariesForUser(
        "USER-001",
        query
    );

    // Assert
    Assert.True(result.IsAllowed);

    Assert.Single(result.Documents);
}
}