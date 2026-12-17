using Microsoft.AspNetCore.Mvc;
using Renoir.Application.DTOs;
using Renoir.Application.Interfaces;

[ApiController]
[Route("api/demo/products")]
public class ProductsController :ControllerBase
{
    private readonly IProductCatalogService _productService;

    public ProductsController(IProductCatalogService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public ActionResult<IReadOnlyList<ProductSummaryDto>>
        GetProducts()
    {
        var products = _productService.GetProducts();

        return Ok(products);
    }

    [HttpGet("{id:int}")]
[ProducesResponseType(
    typeof(ProductSummaryDto),
    StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public ActionResult<ProductSummaryDto> GetProduct(int id)
{
    var product = _productService.GetProductById(id);

    if (product is null)
    {
        return NotFound();
    }

    return Ok(product);
}
}