using Renoir.Application.DTOs;

namespace Renoir.Application.Interfaces;

public interface IProductCatalogService
{
    IReadOnlyList<ProductSummaryDto> GetProducts();

    ProductSummaryDto? GetProductById(int id);
}