using AmrodEcommerce.API.Data;
using AmrodEcommerce.API.Models;

namespace AmrodEcommerce.API.Services;

public interface IProductService
{
    IEnumerable<Product> GetProducts(string? search, decimal? minPrice, decimal? maxPrice, bool? inStock, string? sortBy);
    Product? GetProductById(int id);
}

public interface IOrderService
{
    Task<(OrderConfirmation? Confirmation, string? Error)> PlaceOrderAsync(OrderRequest request);
}

/// <summary>
/// Handles product retrieval and filtering logic.
/// </summary>
public class ProductService : IProductService
{
    public IEnumerable<Product> GetProducts(
        string? search,
        decimal? minPrice,
        decimal? maxPrice,
        bool? inStock,
        string? sortBy)
    {
        var query = ProductDataStore.GetAll().AsQueryable();

        // Search by name (case-insensitive)
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                                  || p.Description.Contains(search, StringComparison.OrdinalIgnoreCase));

        // Price range filter — Price-on-Request (0) products are excluded from price range queries
        if (minPrice.HasValue)
            query = query.Where(p => p.Price >= minPrice.Value || p.IsPriceOnRequest);

        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice.Value && !p.IsPriceOnRequest);

        // Stock filter
        if (inStock == true)
            query = query.Where(p => p.Stock > 0);

        // Sorting
        query = sortBy?.ToLower() switch
        {
            "price_asc"  => query.OrderBy(p => p.Price),
            "price_desc" => query.OrderByDescending(p => p.Price),
            "name_asc"   => query.OrderBy(p => p.Name),
            "name_desc"  => query.OrderByDescending(p => p.Name),
            _            => query.OrderBy(p => p.Id)
        };

        return query.ToList();
    }

    public Product? GetProductById(int id) => ProductDataStore.GetById(id);
}

/// <summary>
/// Handles order placement with stock validation and ERP-style stock deduction.
/// </summary>
public class OrderService : IOrderService
{
    private readonly IProductService _productService;

    public OrderService(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<(OrderConfirmation? Confirmation, string? Error)> PlaceOrderAsync(OrderRequest request)
    {
        // Simulate async ERP/CRM call latency
        await Task.Delay(50);

        var product = _productService.GetProductById(request.ProductId);

        if (product is null)
            return (null, $"Product with ID {request.ProductId} was not found.");

        if (!product.IsAvailable)
            return (null, $"Product '{product.Name}' is currently out of stock.");

        if (product.Stock < request.Quantity)
            return (null, $"Insufficient stock. Only {product.Stock} unit(s) available.");

        if (product.IsPriceOnRequest)
            return (null, "This product is 'Price on Request'. Please contact sales to place an order.");

        // Deduct stock (simulates ERP write-back)
        var stockUpdated = ProductDataStore.UpdateStock(request.ProductId, request.Quantity);
        if (!stockUpdated)
            return (null, "Stock update failed. Please try again.");

        var confirmation = new OrderConfirmation
        {
            OrderReference = $"AMR-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}",
            ProductId      = product.Id,
            ProductName    = product.Name,
            Quantity       = request.Quantity,
            UnitPrice      = product.Price,
            TotalPrice     = product.Price * request.Quantity,
            PlacedAt       = DateTime.UtcNow,
            Status         = "Confirmed"
        };

        return (confirmation, null);
    }
}
