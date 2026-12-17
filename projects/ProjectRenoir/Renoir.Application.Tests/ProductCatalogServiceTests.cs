using Renoir.Application.Services;
using Xunit;

namespace Renoir.Application.Tests;

public class ProductCatalogServiceTests
{
    [Fact]
    public void GetProducts_ReturnsThreeProducts()
    {
        var service = new DemoProductCatalogService();

        var products = service.GetProducts();

        Assert.Equal(3, products.Count);
    }

    [Fact]
    public void GetProductById_ExistingId_ReturnsProduct()
    {
        var service = new DemoProductCatalogService();

        var product = service.GetProductById(2);

        Assert.NotNull(product);

        Assert.Equal("RES Ticketing", product.Name);
    }

    [Fact]
    public void GetProductById_UnknownId_ReturnsNull()
    {
        var service = new DemoProductCatalogService();

        var product = service.GetProductById(99);

        Assert.Null(product);
    }
}