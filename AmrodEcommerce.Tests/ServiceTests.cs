

using AmrodEcommerce.API.Models;
using AmrodEcommerce.API.Services;
using AmrodEcommerce.API.Data;
using Moq;
using Xunit;

namespace AmrodEcommerce.Tests;


public class ProductServiceTests
{
    private readonly ProductService _service = new();

    [Fact]
    public void GetProducts_NoFilters_ReturnsAllProducts()
    {
        var results = _service.GetProducts(null, null, null, null, null);
        Assert.NotEmpty(results);
    }

    [Fact]
    public void GetProducts_SearchByName_ReturnMatchingProducts()
    {
        var results = _service.GetProducts("polo", null, null, null, null).ToList();
        Assert.All(results, p =>
            Assert.True(p.Name.Contains("polo", StringComparison.OrdinalIgnoreCase)
                     || p.Description.Contains("polo", StringComparison.OrdinalIgnoreCase)));
    }

    [Fact]
    public void GetProducts_InStockFilter_ReturnsOnlyAvailableProducts()
    {
        var results = _service.GetProducts(null, null, null, inStock: true, null).ToList();
        Assert.All(results, p => Assert.True(p.Stock > 0));
    }

    [Fact]
    public void GetProducts_PriceAscSort_ReturnsSortedAscending()
    {
        var results = _service.GetProducts(null, null, null, null, "price_asc").ToList();
        for (int i = 1; i < results.Count; i++)
            Assert.True(results[i].Price >= results[i - 1].Price);
    }

    [Fact]
    public void GetProducts_PriceDescSort_ReturnsSortedDescending()
    {
        var results = _service.GetProducts(null, null, null, null, "price_desc").ToList();
        for (int i = 1; i < results.Count; i++)
            Assert.True(results[i].Price <= results[i - 1].Price);
    }

    [Fact]
    public void GetProducts_MinPriceFilter_ExcludesCheaperProducts()
    {
        var results = _service.GetProducts(null, 200m, null, null, null).ToList();
        Assert.All(results, p => Assert.True(p.Price >= 200m || p.IsPriceOnRequest));
    }

    [Fact]
    public void GetProductById_ValidId_ReturnsProduct()
    {
        var product = _service.GetProductById(1);
        Assert.NotNull(product);
        Assert.Equal(1, product.Id);
    }

    [Fact]
    public void GetProductById_InvalidId_ReturnsNull()
    {
        var product = _service.GetProductById(9999);
        Assert.Null(product);
    }
}


public class OrderServiceTests
{
    private Mock<IProductService> CreateMockProductService(Product? product)
    {
        var mock = new Mock<IProductService>();
        mock.Setup(s => s.GetProductById(It.IsAny<int>())).Returns(product);
        return mock;
    }

    [Fact]
    public async Task PlaceOrder_ValidRequest_ReturnsConfirmation()
    {
        var product = new Product { Id = 1, Name = "Test Product", Price = 100m, Stock = 10 };
        var mockService = CreateMockProductService(product);
        var orderService = new OrderService(mockService.Object);

        var (confirmation, error) = await orderService.PlaceOrderAsync(new OrderRequest { ProductId = 1, Quantity = 2 });

        Assert.Null(error);
        Assert.NotNull(confirmation);
        Assert.Equal(200m, confirmation.TotalPrice);
        Assert.StartsWith("AMR-", confirmation.OrderReference);
    }

    [Fact]
    public async Task PlaceOrder_ProductNotFound_ReturnsError()
    {
        var mockService = CreateMockProductService(null);
        var orderService = new OrderService(mockService.Object);

        var (confirmation, error) = await orderService.PlaceOrderAsync(new OrderRequest { ProductId = 999, Quantity = 1 });

        Assert.Null(confirmation);
        Assert.Contains("not found", error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task PlaceOrder_OutOfStock_ReturnsError()
    {
        var product = new Product { Id = 2, Name = "Out of Stock Product", Price = 50m, Stock = 0 };
        var mockService = CreateMockProductService(product);
        var orderService = new OrderService(mockService.Object);

        var (confirmation, error) = await orderService.PlaceOrderAsync(new OrderRequest { ProductId = 2, Quantity = 1 });

        Assert.Null(confirmation);
        Assert.Contains("out of stock", error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task PlaceOrder_InsufficientStock_ReturnsError()
    {
        var product = new Product { Id = 3, Name = "Low Stock Product", Price = 75m, Stock = 2 };
        var mockService = CreateMockProductService(product);
        var orderService = new OrderService(mockService.Object);

        var (confirmation, error) = await orderService.PlaceOrderAsync(new OrderRequest { ProductId = 3, Quantity = 10 });

        Assert.Null(confirmation);
        Assert.Contains("Insufficient", error);
    }

    [Fact]
    public async Task PlaceOrder_PriceOnRequest_ReturnsError()
    {
        var product = new Product { Id = 4, Name = "POR Product", Price = 0m, Stock = 5 };
        var mockService = CreateMockProductService(product);
        var orderService = new OrderService(mockService.Object);

        var (confirmation, error) = await orderService.PlaceOrderAsync(new OrderRequest { ProductId = 4, Quantity = 1 });

        Assert.Null(confirmation);
        Assert.Contains("Price on Request", error);
    }
}


public class OrderRequestValidationTests
{
    private static IList<System.ComponentModel.DataAnnotations.ValidationResult> Validate(object model)
    {
        var ctx = new System.ComponentModel.DataAnnotations.ValidationContext(model);
        var results = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
        System.ComponentModel.DataAnnotations.Validator.TryValidateObject(model, ctx, results, true);
        return results;
    }

    [Fact]
    public void OrderRequest_ValidData_PassesValidation()
    {
        var request = new OrderRequest { ProductId = 1, Quantity = 5 };
        var errors = Validate(request);
        Assert.Empty(errors);
    }

    [Fact]
    public void OrderRequest_ZeroProductId_FailsValidation()
    {
        var request = new OrderRequest { ProductId = 0, Quantity = 1 };
        var errors = Validate(request);
        Assert.NotEmpty(errors);
    }

    [Fact]
    public void OrderRequest_ZeroQuantity_FailsValidation()
    {
        var request = new OrderRequest { ProductId = 1, Quantity = 0 };
        var errors = Validate(request);
        Assert.NotEmpty(errors);
    }

    [Fact]
    public void OrderRequest_NegativeQuantity_FailsValidation()
    {
        var request = new OrderRequest { ProductId = 1, Quantity = -5 };
        var errors = Validate(request);
        Assert.NotEmpty(errors);
    }
}
