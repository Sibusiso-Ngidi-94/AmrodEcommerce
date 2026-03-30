using AmrodEcommerce.Web.Models;
using AmrodEcommerce.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace AmrodEcommerce.Web.Controllers;


public class CartController : Controller
{
    private readonly CartService _cartService;
    private readonly ApiClient _apiClient;

    public CartController(CartService cartService, ApiClient apiClient)
    {
        _cartService = cartService;
        _apiClient   = apiClient;
    }

    
    public IActionResult Index()
    {
        var cart = _cartService.GetCart();
        return View(cart);
    }

   
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int quantity = 1)
    {
        if (quantity < 1)
        {
            TempData["Error"] = "Quantity must be at least 1.";
            return RedirectToAction("Product", "Home", new { id = productId });
        }

        var product = await _apiClient.GetProductByIdAsync(productId);
        if (product is null)
        {
            TempData["Error"] = "Product not found.";
            return RedirectToAction("Index", "Home");
        }

        var (success, error) = _cartService.AddItem(product, quantity);
        if (!success)
            TempData["Error"] = error;
        else
            TempData["Success"] = $"\"{product.Name}\" added to cart.";

        return RedirectToAction("Product", "Home", new { id = productId });
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateQuantity(int productId, int quantity)
    {
        _cartService.UpdateQuantity(productId, quantity);
        return RedirectToAction(nameof(Index));
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int productId)
    {
        _cartService.RemoveItem(productId);
        TempData["Success"] = "Item removed from cart.";
        return RedirectToAction(nameof(Index));
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout()
    {
        var cart = _cartService.GetCart();
        if (cart.IsEmpty)
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction(nameof(Index));
        }

        var orderRefs   = new List<string>();
        var failedItems = new List<string>();

        foreach (var item in cart.Items)
        {
            var (success, orderRef, error) = await _apiClient.PlaceOrderAsync(item.ProductId, item.Quantity);
            if (success && orderRef is not null)
                orderRefs.Add(orderRef);
            else
                failedItems.Add($"{item.Name}: {error}");
        }

        if (failedItems.Any())
        {
            TempData["Error"] = "Some items could not be ordered: " + string.Join("; ", failedItems);
            return RedirectToAction(nameof(Index));
        }

        _cartService.ClearCart();
        TempData["OrderRefs"]  = string.Join(", ", orderRefs);
        TempData["Success"]    = "Order placed successfully!";
        return RedirectToAction(nameof(OrderConfirmation));
    }

   
    public IActionResult OrderConfirmation()
    {
        ViewBag.OrderRefs = TempData["OrderRefs"];
        return View();
    }
}
