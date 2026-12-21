using Renoir.Application.DTOs;
using Renoir.Application.Interfaces;
using Renoir.Domain.AccessControl;
using Renoir.Application.Mappings;
using Renoir.Application.Queries;
using Renoir.Application.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Renoir.Application.Exceptions;

namespace Renoir.Application.Services;

public sealed class DocumentAccessService
{
    private readonly IProductMembershipStore _membershipStore;

    private readonly PermissionEvaluationService _permissionService;

    private readonly IDocumentCatalogService _documentService;
    private readonly int _maxSummaryResults;

    private readonly ILogger<DocumentAccessService> _logger;

    public DocumentAccessService(
    IProductMembershipStore membershipStore,
    PermissionEvaluationService permissionService,
    IDocumentCatalogService documentService,
    DocumentQuerySettings? settings = null,
    ILogger<DocumentAccessService>? logger = null)
{
    _membershipStore = membershipStore;
    _permissionService = permissionService;
    _documentService = documentService;

    settings ??= new DocumentQuerySettings();

    _maxSummaryResults = settings.MaxSummaryResults;

    _logger = logger ??
        NullLogger<DocumentAccessService>.Instance;
}

  public DocumentListResult GetDocumentsForUser(
    string userId,
    int productId)
{
    _logger.LogDebug(
        "Evaluating document access for product {ProductId}",
        productId
    );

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
        _logger.LogWarning(
            "Document access denied for product {ProductId}",
            productId
        );

        return new DocumentListResult(
            false,
            Array.Empty<DocumentDto>()
        );
    }

    IReadOnlyList<DocumentDto> documents;

try
{
    documents = _documentService
        .GetDocumentsByProductId(productId);
}
catch (TimeoutException exception)
{
    throw new DocumentCatalogUnavailableException(
        "The document catalogue is temporarily unavailable.",
        exception
    );
}

    _logger.LogInformation(
        "Retrieved {DocumentCount} documents for product {ProductId}",
        documents.Count,
        productId
    );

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
    .Take(_maxSummaryResults)
    .Select(DocumentMapper.ToSummary)
    .ToList();

    return new DocumentSummaryListResult(
        true,
        summaries
    );
}
}