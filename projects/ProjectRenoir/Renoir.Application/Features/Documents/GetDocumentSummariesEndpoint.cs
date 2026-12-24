using Renoir.Application.DTOs;
using Renoir.Application.Queries;
using Renoir.Application.Services;

namespace Renoir.Application.Features.Documents;

public sealed class GetDocumentSummariesEndpoint
{
    private readonly DocumentAccessService _documentAccessService;

    public GetDocumentSummariesEndpoint(
        DocumentAccessService documentAccessService)
    {
        _documentAccessService = documentAccessService;
    }

    public DocumentSummaryListResult Execute(
        string userId,
        DocumentListQuery request)
    {
        return _documentAccessService
            .GetDocumentSummariesForUser(
                userId,
                request
            );
    }
}