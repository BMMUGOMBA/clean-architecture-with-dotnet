using Renoir.Application.DTOs;
using Renoir.Application.Interfaces;
using Renoir.Domain.AccessControl;
using Renoir.Application.Mappings;
using Renoir.Application.Queries;

namespace Renoir.Application.Services;

public sealed class DocumentAccessService
{
    private readonly IProductMembershipStore _membershipStore;

    private readonly PermissionEvaluationService _permissionService;

    private readonly IDocumentCatalogService _documentService;

    public DocumentAccessService(
        IProductMembershipStore membershipStore,
        PermissionEvaluationService permissionService,
        IDocumentCatalogService documentService)
    {
        _membershipStore = membershipStore;
        _permissionService = permissionService;
        _documentService = documentService;
    }

    public DocumentListResult GetDocumentsForUser(
        string userId,
        int productId)
    {
        var membership = _membershipStore.FindMembership(
            userId,
            productId
        );

        bool isAllowed = _permissionService.HasPermission(
            userId,
            productId,
            membership,
            ProductPermission.Read
        );

        if (!isAllowed)
        {
            return new DocumentListResult(
                false,
                Array.Empty<DocumentDto>()
            );
        }

        var documents = _documentService
            .GetDocumentsByProductId(productId);

        return new DocumentListResult(
            true,
            documents
        );
    }

    public DocumentSummaryListResult GetDocumentSummariesForUser(
    string userId,
    DocumentListQuery query)
{
    var result = GetDocumentsForUser(
        userId,
        query.ProductId
    );

    if (!result.IsAllowed)
    {
        return new DocumentSummaryListResult(
            false,
            Array.Empty<DocumentSummaryDto>()
        );
    }

    var summaries = result.Documents
        .Select(DocumentMapper.ToSummary)
        .ToList();

    return new DocumentSummaryListResult(
        true,
        summaries
    );
}
}