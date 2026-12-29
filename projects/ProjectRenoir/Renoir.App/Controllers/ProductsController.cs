using Microsoft.AspNetCore.Mvc;
using Renoir.Application.DTOs;
using Renoir.Application.Interfaces;

namespace Renoir.App.Controllers;

[ApiController]
[Route("api/demo/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductCatalogService
        _productService;

    public ProductsController(
        IProductCatalogService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    [ProducesResponseType(
        typeof(IReadOnlyList<ProductSummaryDto>),
        StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<ProductSummaryDto>>
        GetProducts()
    {
        var products =
            _productService.GetProducts();

        return Ok(products);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(
        typeof(ProductSummaryDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        StatusCodes.Status404NotFound)]
    public ActionResult<ProductSummaryDto>
        GetProduct(int id)
    {
        if (id <= 0)
        {
            return BadRequest(new
            {
                Message =
                    "Product ID must be greater than zero."
            });
        }

        var product =
            _productService.GetProductById(id);

        if (product is null)
        {
            return NotFound();
        }

        return Ok(product);
    }
}