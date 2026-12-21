using Microsoft.Extensions.Caching.Memory;
using Renoir.Application.DTOs;
using Renoir.Application.Interfaces;

namespace Renoir.Application.Services;

public sealed class CachedDocumentCatalogService
    : IDocumentCatalogService
{
    private readonly IDocumentCatalogService _inner;
    private readonly IMemoryCache _cache;

    public CachedDocumentCatalogService(
        IDocumentCatalogService inner,
        IMemoryCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public IReadOnlyList<DocumentDto> GetDocumentsByProductId(
        int productId)
    {
        var cacheKey = CreateCacheKey(productId);

        if (_cache.TryGetValue(
                cacheKey,
                out IReadOnlyList<DocumentDto>? cachedDocuments)
            && cachedDocuments is not null)
        {
            return cachedDocuments;
        }

        var documents = _inner.GetDocumentsByProductId(
            productId
        );

        var snapshot = Array.AsReadOnly(
            documents.Select(document =>
                document with
                {
                    Items = Array.AsReadOnly(
                        document.Items.ToArray()
                    )
                }
            ).ToArray()
        );

        _cache.Set(
            cacheKey,
            snapshot,
            TimeSpan.FromMinutes(2)
        );

        return snapshot;
    }

    public DocumentDto? GetDocumentById(
        int productId,
        int documentId)
    {
        return _inner.GetDocumentById(
            productId,
            documentId
        );
    }

    public void Invalidate(int productId)
    {
        _cache.Remove(CreateCacheKey(productId));
    }

    private static string CreateCacheKey(int productId)
    {
        return $"reno ir:documents:product:{productId}"
            .Replace("reno ir", "renoir");
    }
}