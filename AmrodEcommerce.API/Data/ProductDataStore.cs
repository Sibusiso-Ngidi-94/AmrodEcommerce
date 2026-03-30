using AmrodEcommerce.API.Models;

namespace AmrodEcommerce.API.Data;


public static class ProductDataStore
{
    private static readonly List<Product> _products = new()
    {
        new Product
        {
            Id = 1,
            Name = "Classic Polo Shirt",
            Description = "Premium 100% cotton polo shirt, ideal for corporate branding. Available in multiple colours.",
            Price = 299.99m,
            Stock = 150,
            ImageUrl = "https://picsum.photos/seed/polo/400/300",
            Category = "Apparel"
        },
        new Product
        {
            Id = 2,
            Name = "Executive Pen Set",
            Description = "Sleek stainless steel pen set with laser engraving options. Presented in a gift box.",
            Price = 149.50m,
            Stock = 80,
            ImageUrl = "https://picsum.photos/seed/pen/400/300",
            Category = "Stationery"
        },
        new Product
        {
            Id = 3,
            Name = "Corporate Laptop Bag",
            Description = "Durable 15.6\" laptop bag with padded compartments and branding space on the front flap.",
            Price = 549.00m,
            Stock = 45,
            ImageUrl = "https://picsum.photos/seed/bag/400/300",
            Category = "Bags"
        },
        new Product
        {
            Id = 4,
            Name = "Branded Water Bottle",
            Description = "500ml double-walled stainless steel water bottle. Keeps drinks cold for 24hrs, hot for 12hrs.",
            Price = 199.00m,
            Stock = 200,
            ImageUrl = "https://picsum.photos/seed/bottle/400/300",
            Category = "Drinkware"
        },
        new Product
        {
            Id = 5,
            Name = "USB Flash Drive 32GB",
            Description = "USB 3.0 flash drive with custom printing. Fast transfer speeds, available in multiple colours.",
            Price = 89.99m,
            Stock = 0, // Out of stock example
            ImageUrl = "https://picsum.photos/seed/usb/400/300",
            Category = "Technology"
        },
        new Product
        {
            Id = 6,
            Name = "Corporate Umbrella",
            Description = "Large windproof umbrella with full-colour UV printing on canopy. Auto-open mechanism.",
            Price = 349.00m,
            Stock = 60,
            ImageUrl = "https://picsum.photos/seed/umbrella/400/300",
            Category = "Lifestyle"
        },
        new Product
        {
            Id = 7,
            Name = "Custom Mug",
            Description = "Ceramic 330ml mug with full wrap-around printing. Microwave and dishwasher safe.",
            Price = 79.99m,
            Stock = 300,
            ImageUrl = "https://picsum.photos/seed/mug/400/300",
            Category = "Drinkware"
        },
        new Product
        {
            Id = 8,
            Name = "Premium Notebook",
            Description = "A5 hardcover notebook with 192 ruled pages and an elastic closure band.",
            Price = 119.00m,
            Stock = 120,
            ImageUrl = "https://picsum.photos/seed/notebook/400/300",
            Category = "Stationery"
        },
        new Product
        {
            Id = 9,
            Name = "Branded Hoodie",
            Description = "Fleece-lined hoodie with kangaroo pocket. Premium embroidery or transfer printing.",
            Price = 0m, // Price on Request
            Stock = 75,
            ImageUrl = "https://picsum.photos/seed/hoodie/400/300",
            Category = "Apparel"
        },
        new Product
        {
            Id = 10,
            Name = "Wireless Charger Pad",
            Description = "Qi-compatible 10W wireless charging pad with custom top plate branding.",
            Price = 429.00m,
            Stock = 30,
            ImageUrl = "https://picsum.photos/seed/charger/400/300",
            Category = "Technology"
        }
    };

    public static IEnumerable<Product> GetAll() => _products.AsReadOnly();

    public static Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

   
    public static bool UpdateStock(int productId, int quantityToDeduct)
    {
        var product = GetById(productId);
        if (product is null) return false;
        if (product.Stock < quantityToDeduct) return false;

        product.Stock -= quantityToDeduct;
        return true;
    }
}
