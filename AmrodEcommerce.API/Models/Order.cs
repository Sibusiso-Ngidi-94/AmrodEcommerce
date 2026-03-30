using System.ComponentModel.DataAnnotations;

namespace AmrodEcommerce.API.Models;


public class OrderRequest
{
    [Required(ErrorMessage = "ProductId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "ProductId must be a positive integer.")]
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Quantity is required.")]
    [Range(1, 9999, ErrorMessage = "Quantity must be between 1 and 9999.")]
    public int Quantity { get; set; }


    [MaxLength(500)]
    public string? Notes { get; set; }
}


public class OrderConfirmation
{
    public string OrderReference { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime PlacedAt { get; set; }
    public string Status { get; set; } = "Confirmed";
}


public class ApiError
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public IDictionary<string, string[]>? ValidationErrors { get; set; }
}
