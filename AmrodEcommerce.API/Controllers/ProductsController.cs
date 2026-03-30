using AmrodEcommerce.API.Models;
using AmrodEcommerce.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace AmrodEcommerce.API.Controllers;


[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(IProductService productService, ILogger<ProductsController> logger)
    {
        _productService = productService;
        _logger = logger;
    }

   
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Product>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    public IActionResult GetProducts(
        [FromQuery] string? search    = null,
        [FromQuery] decimal? minPrice = null,
        [FromQuery] decimal? maxPrice = null,
        [FromQuery] bool? inStock     = null,
        [FromQuery] string? sortBy    = null)
    {
        
        if (minPrice.HasValue && minPrice < 0)
            return BadRequest(new ApiError { Code = "INVALID_FILTER", Message = "minPrice must be >= 0." });

        if (maxPrice.HasValue && maxPrice < 0)
            return BadRequest(new ApiError { Code = "INVALID_FILTER", Message = "maxPrice must be >= 0." });

        if (minPrice.HasValue && maxPrice.HasValue && minPrice > maxPrice)
            return BadRequest(new ApiError { Code = "INVALID_FILTER", Message = "minPrice cannot exceed maxPrice." });

        try
        {
            var products = _productService.GetProducts(search, minPrice, maxPrice, inStock, sortBy);
            return Ok(products);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching products");
            return StatusCode(500, new ApiError { Code = "SERVER_ERROR", Message = "An unexpected error occurred." });
        }
    }

    
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Product), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    public IActionResult GetProduct(int id)
    {
        var product = _productService.GetProductById(id);
        if (product is null)
            return NotFound(new ApiError { Code = "NOT_FOUND", Message = $"Product {id} not found." });

        return Ok(product);
    }
}
