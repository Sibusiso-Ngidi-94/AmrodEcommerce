using AmrodEcommerce.Web.Models;
using System.Text.Json;

namespace AmrodEcommerce.Web.Services;


public class CartService
{
    private const string CartSessionKey = "Cart";

    private readonly IHttpContextAccessor _httpContextAccessor;

    public CartService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ISession Session => _httpContextAccessor.HttpContext!.Session;

    public CartViewModel GetCart()
    {
        var json = Session.GetString(CartSessionKey);
        if (string.IsNullOrEmpty(json))
            return new CartViewModel();

        return JsonSerializer.Deserialize<CartViewModel>(json) ?? new CartViewModel();
    }

   
    public (bool Success, string? Error) AddItem(ProductViewModel product, int quantity = 1)
    {
        if (!product.IsAvailable)
            return (false, "This product is currently out of stock.");

        if (product.IsPriceOnRequest)
            return (false, "Price on Request products cannot be added to the cart directly. Please contact sales.");

        if (quantity < 1)
            return (false, "Quantity must be at least 1.");

        var cart = GetCart();
        var existing = cart.Items.FirstOrDefault(i => i.ProductId == product.Id);

        if (existing is not null)
            existing.Quantity += quantity;
        else
            cart.Items.Add(new CartItem
            {
                ProductId = product.Id,
                Name      = product.Name,
                Price     = product.Price,
                Quantity  = quantity,
                ImageUrl  = product.ImageUrl
            });

        SaveCart(cart);
        return (true, null);
    }

    public bool RemoveItem(int productId)
    {
        var cart = GetCart();
        var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
        if (item is null) return false;

        cart.Items.Remove(item);
        SaveCart(cart);
        return true;
    }

    public bool UpdateQuantity(int productId, int quantity)
    {
        if (quantity < 1) return RemoveItem(productId);

        var cart = GetCart();
        var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
        if (item is null) return false;

        item.Quantity = quantity;
        SaveCart(cart);
        return true;
    }

    public void ClearCart()
    {
        Session.Remove(CartSessionKey);
    }

    public int GetItemCount() => GetCart().ItemCount;

    private void SaveCart(CartViewModel cart)
    {
        Session.SetString(CartSessionKey, JsonSerializer.Serialize(cart));
    }
}
