

using AmrodEcommerce.API.Controllers;
using AmrodEcommerce.API.Models;
using AmrodEcommerce.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace AmrodEcommerce.Tests;

public class ProductsControllerTests
{
    private static ProductsController BuildController(IProductService? svc = null)
    {
        svc ??= new AmrodEcommerce.API.Services.ProductService();
        var logger = new Mock<ILogger<ProductsController>>();
        var controller = new ProductsController(svc, logger.Object);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        return controller;
    }

    [Fact]
    public void GetProducts_NoParams_Returns200WithProducts()
    {
        var controller = BuildController();
        var result = controller.GetProducts() as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        var products = result.Value as IEnumerable<Product>;
        Assert.NotNull(products);
        Assert.NotEmpty(products);
    }

    [Fact]
    public void GetProducts_NegativeMinPrice_Returns400()
    {
        var controller = BuildController();
        var result = controller.GetProducts(minPrice: -10) as BadRequestObjectResult;

        Assert.NotNull(result);
        Assert.Equal(400, result.StatusCode);
        var error = result.Value as ApiError;
        Assert.Equal("INVALID_FILTER", error?.Code);
    }

    [Fact]
    public void GetProducts_MinGreaterThanMax_Returns400()
    {
        var controller = BuildController();
        var result = controller.GetProducts(minPrice: 500, maxPrice: 100) as BadRequestObjectResult;

        Assert.NotNull(result);
        Assert.Equal(400, result.StatusCode);
    }

    [Fact]
    public void GetProduct_ValidId_Returns200()
    {
        var controller = BuildController();
        var result = controller.GetProduct(1) as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        var product = result.Value as Product;
        Assert.Equal(1, product?.Id);
    }

    [Fact]
    public void GetProduct_InvalidId_Returns404()
    {
        var controller = BuildController();
        var result = controller.GetProduct(99999) as NotFoundObjectResult;

        Assert.NotNull(result);
        Assert.Equal(404, result.StatusCode);
        var error = result.Value as ApiError;
        Assert.Equal("NOT_FOUND", error?.Code);
    }
}

public class OrdersControllerTests
{
    private static OrdersController BuildController(IOrderService orderSvc)
    {
        var logger = new Mock<ILogger<OrdersController>>();
        var controller = new OrdersController(orderSvc, logger.Object);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        return controller;
    }

    [Fact]
    public async Task PlaceOrder_ValidRequest_Returns201()
    {
        var mockOrderSvc = new Mock<IOrderService>();
        mockOrderSvc
            .Setup(s => s.PlaceOrderAsync(It.IsAny<OrderRequest>()))
            .ReturnsAsync((new OrderConfirmation
            {
                OrderReference = "AMR-20260328-ABCDEF",
                ProductId      = 1,
                ProductName    = "Polo Shirt",
                Quantity       = 2,
                UnitPrice      = 299.99m,
                TotalPrice     = 599.98m,
                PlacedAt       = DateTime.UtcNow,
                Status         = "Confirmed"
            }, (string?)null));

        var controller = BuildController(mockOrderSvc.Object);
        var result = await controller.PlaceOrder(new OrderRequest { ProductId = 1, Quantity = 2 })
                     as CreatedAtActionResult;

        Assert.NotNull(result);
        Assert.Equal(201, result.StatusCode);
        var confirmation = result.Value as OrderConfirmation;
        Assert.StartsWith("AMR-", confirmation?.OrderReference);
    }

    [Fact]
    public async Task PlaceOrder_ProductNotFound_Returns404()
    {
        var mockOrderSvc = new Mock<IOrderService>();
        mockOrderSvc
            .Setup(s => s.PlaceOrderAsync(It.IsAny<OrderRequest>()))
            .ReturnsAsync(((OrderConfirmation?)null, "Product with ID 999 was not found."));

        var controller = BuildController(mockOrderSvc.Object);
        var result = await controller.PlaceOrder(new OrderRequest { ProductId = 999, Quantity = 1 })
                     as NotFoundObjectResult;

        Assert.NotNull(result);
        Assert.Equal(404, result.StatusCode);
    }

    [Fact]
    public async Task PlaceOrder_OutOfStock_Returns422()
    {
        var mockOrderSvc = new Mock<IOrderService>();
        mockOrderSvc
            .Setup(s => s.PlaceOrderAsync(It.IsAny<OrderRequest>()))
            .ReturnsAsync(((OrderConfirmation?)null, "Product 'USB Flash Drive 32GB' is currently out of stock."));

        var controller = BuildController(mockOrderSvc.Object);
        var result = await controller.PlaceOrder(new OrderRequest { ProductId = 5, Quantity = 1 })
                     as UnprocessableEntityObjectResult;

        Assert.NotNull(result);
        Assert.Equal(422, result.StatusCode);
        var error = result.Value as ApiError;
        Assert.Equal("ORDER_REJECTED", error?.Code);
    }
}
