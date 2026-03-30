using AmrodEcommerce.Web.Models;
using System.Text.Json;

namespace AmrodEcommerce.Web.Services;


public class ApiClient
{
    private readonly HttpClient _http;
    private readonly ILogger<ApiClient> _logger;

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ApiClient(HttpClient http, ILogger<ApiClient> logger)
    {
        _http   = http;
        _logger = logger;
    }

   
    public async Task<List<ProductViewModel>> GetProductsAsync(
        string? search   = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        bool inStock      = false,
        string? sortBy    = null)
    {
        var query = BuildQuery(search, minPrice, maxPrice, inStock, sortBy);
        try
        {
            var response = await _http.GetAsync($"api/products{query}");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<ProductViewModel>>(json, _jsonOptions) ?? new();
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to fetch products from API. Query: {Query}", query);
            return new(); 
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error fetching products");
            return new();
        }
    }

   
    public async Task<ProductViewModel?> GetProductByIdAsync(int id)
    {
        try
        {
            var response = await _http.GetAsync($"api/products/{id}");
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ProductViewModel>(json, _jsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching product {Id}", id);
            return null;
        }
    }

  
    public async Task<(bool Success, string? OrderRef, string? Error)> PlaceOrderAsync(int productId, int quantity)
    {
        try
        {
            var payload = JsonSerializer.Serialize(new { productId, quantity });
            var content = new StringContent(payload, System.Text.Encoding.UTF8, "application/json");

            var response = await _http.PostAsync("api/orders", content);
            var body     = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                using var doc = JsonDocument.Parse(body);
                var orderRef  = doc.RootElement.GetProperty("orderReference").GetString();
                return (true, orderRef, null);
            }

            
            using var errDoc  = JsonDocument.Parse(body);
            var errMessage    = errDoc.RootElement.TryGetProperty("message", out var msgEl)
                ? msgEl.GetString() ?? "Unknown error"
                : "An error occurred placing your order.";

            return (false, null, errMessage);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error placing order for product {ProductId}", productId);
            return (false, null, "Could not connect to the order service. Please try again.");
        }
    }

    private static string BuildQuery(string? search, decimal? minPrice, decimal? maxPrice, bool inStock, string? sortBy)
    {
        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(search)) parts.Add($"search={Uri.EscapeDataString(search)}");
        if (minPrice.HasValue)                  parts.Add($"minPrice={minPrice}");
        if (maxPrice.HasValue)                  parts.Add($"maxPrice={maxPrice}");
        if (inStock)                            parts.Add("inStock=true");
        if (!string.IsNullOrWhiteSpace(sortBy)) parts.Add($"sortBy={sortBy}");
        return parts.Any() ? "?" + string.Join("&", parts) : string.Empty;
    }
}
