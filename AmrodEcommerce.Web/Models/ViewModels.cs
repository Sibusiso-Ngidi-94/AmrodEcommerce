namespace AmrodEcommerce.Web.Models;


public class ProductViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public bool IsPriceOnRequest { get; set; }
    public bool IsAvailable { get; set; }

    
    public string DisplayPrice => IsPriceOnRequest ? "Price on Request" : $"R {Price:N2}";
}


public class ProductListViewModel
{
    public IEnumerable<ProductViewModel> Products { get; set; } = Enumerable.Empty<ProductViewModel>();

   
    public string? Search { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public bool InStockOnly { get; set; }
    public string? SortBy { get; set; }

    public int TotalCount => Products.Count();
    public string PageTitle => string.IsNullOrWhiteSpace(Search) ? "Product Catalog" : $"Search: \"{Search}\"";
}


public class CartItem
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public decimal LineTotal => Price * Quantity;
}


public class CartViewModel
{
    public List<CartItem> Items { get; set; } = new();
    public decimal SubTotal => Items.Sum(i => i.LineTotal);
    public decimal Vat => SubTotal * 0.15m;  // 15% South African VAT
    public decimal Total => SubTotal + Vat;
    public int ItemCount => Items.Sum(i => i.Quantity);
    public bool IsEmpty => !Items.Any();
}
