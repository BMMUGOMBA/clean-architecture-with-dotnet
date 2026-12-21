using Microsoft.Extensions.Caching.Memory;
using Renoir.Application.Services;
using Renoir.Application.Tests.TestDoubles;
using Xunit;

namespace Renoir.Application.Tests;

public class CachedDocumentCatalogServiceTests
{
    [Fact]
    public void GetDocumentsByProductId_RepeatedRequest_UsesCache()
    {
        // Arrange
        using var cache =
            new MemoryCache(new MemoryCacheOptions());

        var innerService =
            new SpyDocumentCatalogService();

        var service = new CachedDocumentCatalogService(
            innerService,
            cache
        );

        // Act
        service.GetDocumentsByProductId(1);

        service.GetDocumentsByProductId(1);

        // Assert
        Assert.Equal(1, innerService.CallCount);
    }

    [Fact]
    public void GetDocumentsByProductId_DifferentProducts_UsesSeparateKeys()
    {
        // Arrange
        using var cache =
            new MemoryCache(new MemoryCacheOptions());

        var innerService =
            new SpyDocumentCatalogService();

        var service = new CachedDocumentCatalogService(
            innerService,
            cache
        );

        // Act
        service.GetDocumentsByProductId(1);

        service.GetDocumentsByProductId(2);

        // Assert
        Assert.Equal(2, innerService.CallCount);
    }

    [Fact]
    public void Invalidate_RemovesCachedDocuments()
    {
        // Arrange
        using var cache =
            new MemoryCache(new MemoryCacheOptions());

        var innerService =
            new SpyDocumentCatalogService();

        var service = new CachedDocumentCatalogService(
            innerService,
            cache
        );

        // Act
        service.GetDocumentsByProductId(1);

        service.Invalidate(1);

        service.GetDocumentsByProductId(1);

        // Assert
        Assert.Equal(2, innerService.CallCount);
    }
}