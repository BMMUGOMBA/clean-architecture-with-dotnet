using Renoir.Application.DTOs;
using Renoir.Application.Interfaces;

namespace Renoir.Application.Services;

public sealed class DemoProductCatalogService : IProductCatalogService
{
    public IReadOnlyList<ProductSummaryDto> GetProducts()
    {
        return new ProductSummaryDto[]
        {
            new ProductSummaryDto(
                1,
                "Merchant Portal",
                "Merchant management application."),

            new ProductSummaryDto(
                2,
                "RES Ticketing",
                "Ticket management application."),

            new ProductSummaryDto(
                3,
                "Rates Portal",
                "Exchange rate management application.")
        };
    }

    public ProductSummaryDto? GetProductById(int id)
    {
        return GetProducts()
            .FirstOrDefault(product => product.Id == id);
    }
}