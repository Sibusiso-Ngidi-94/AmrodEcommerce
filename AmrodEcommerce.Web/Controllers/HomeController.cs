using AmrodEcommerce.Web.Models;
using AmrodEcommerce.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace AmrodEcommerce.Web.Controllers;


public class HomeController : Controller
{
    private readonly ApiClient _apiClient;

    public HomeController(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index(
        string? search   = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        bool inStockOnly  = false,
        string? sortBy    = null)
    {
        if (minPrice.HasValue && minPrice < 0)
            ModelState.AddModelError("minPrice", "Minimum price must be 0 or greater.");

        if (maxPrice.HasValue && maxPrice < 0)
            ModelState.AddModelError("maxPrice", "Maximum price must be 0 or greater.");

        if (minPrice.HasValue && maxPrice.HasValue && minPrice > maxPrice)
            ModelState.AddModelError("priceRange", "Minimum price cannot exceed maximum price.");

        List<ProductViewModel> products = new();
        if (ModelState.IsValid)
        {
            products = await _apiClient.GetProductsAsync(search, minPrice, maxPrice, inStockOnly, sortBy);
        }

        var vm = new ProductListViewModel
        {
            Products    = products,
            Search      = search,
            MinPrice    = minPrice,
            MaxPrice    = maxPrice,
            InStockOnly = inStockOnly,
            SortBy      = sortBy
        };

        return View(vm);
    }

   
    public async Task<IActionResult> Product(int id)
    {
        var product = await _apiClient.GetProductByIdAsync(id);

        if (product is null)
        {
            TempData["Error"] = "Product not found.";
            return RedirectToAction(nameof(Index));
        }

        
        ViewBag.MetaDescription = product.Description.Length > 160
            ? product.Description[..157] + "..."
            : product.Description;
        ViewBag.MetaTitle = $"{product.Name} | Amrod Promotional Products";

        return View(product);
    }

    public IActionResult Error()
    {
        return View();
    }
}
