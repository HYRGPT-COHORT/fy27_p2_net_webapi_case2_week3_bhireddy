using Microsoft.AspNetCore.Mvc;
using OnlineShoppingApi.Services;

namespace OnlineShoppingApi.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllProducts()
    {
        var products = await _productService.GetAllProductsAsync();
        return Ok(products);
    }

    [HttpGet("search")]
    public async Task<IActionResult> GetProductsByName([FromQuery] string search)
    {
        var products = await _productService.SearchProductsAsync(search);

        if (products.Count == 0)
            return NotFound($"No products matched '{search.Trim()}'.");

        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetProduct(int id)
    {
        var product = await _productService.GetProductAsync(id);
        if(product == null)
        {
            return NotFound($"Product with ID {id} was not found.");
        }
        return Ok(product);
    }
}