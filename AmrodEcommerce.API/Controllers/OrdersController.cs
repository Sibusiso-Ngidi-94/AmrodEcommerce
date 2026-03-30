using AmrodEcommerce.API.Models;
using AmrodEcommerce.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace AmrodEcommerce.API.Controllers;


[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    
   
    [HttpPost]
    [ProducesResponseType(typeof(OrderConfirmation), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PlaceOrder([FromBody] OrderRequest request)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    x => x.Key,
                    x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray());

            return BadRequest(new ApiError
            {
                Code             = "VALIDATION_ERROR",
                Message          = "One or more validation errors occurred.",
                ValidationErrors = errors
            });
        }

        try
        {
            var (confirmation, error) = await _orderService.PlaceOrderAsync(request);

            if (error is not null)
            {
                
                if (error.Contains("not found"))
                    return NotFound(new ApiError { Code = "NOT_FOUND", Message = error });

                return UnprocessableEntity(new ApiError { Code = "ORDER_REJECTED", Message = error });
            }

            return CreatedAtAction(nameof(PlaceOrder), new { id = confirmation!.OrderReference }, confirmation);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error placing order for product {ProductId}", request.ProductId);
            return StatusCode(500, new ApiError { Code = "SERVER_ERROR", Message = "An unexpected error occurred." });
        }
    }
}
