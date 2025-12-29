using System.Text.Json;
using ClientApp.Models;

namespace ClientApp.Services;

public class ProductService
{
    private readonly HttpClient _http;
    private Product[]? _cache;
    private DateTime _cacheTime = DateTime.MinValue;
    private readonly TimeSpan _cacheDuration = TimeSpan.FromSeconds(30);

    public ProductService(HttpClient http)
    {
        _http = http;
    }

    public async Task<Product[]?> GetProductsAsync(CancellationToken ct = default)
    {
        if (_cache != null && (DateTime.UtcNow - _cacheTime) < _cacheDuration)
        {
            return _cache;
        }

        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(TimeSpan.FromSeconds(10));

        var response = await _http.GetAsync("/api/productlist", cts.Token);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cts.Token);

        // Quick guard: if the server returned HTML (starts with '<') it's likely an error page or wrong host.
        if (!string.IsNullOrWhiteSpace(json) && json.TrimStart().StartsWith('<'))
        {
            var snippet = json.Length > 200 ? json.Substring(0, 200) + "..." : json;
            throw new JsonException($"Invalid JSON received from server: response appears to be HTML. Response snippet: {snippet}");
        }

        _cache = JsonSerializer.Deserialize<Product[]>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        _cacheTime = DateTime.UtcNow;

        return _cache;
    }

    public void InvalidateCache()
    {
        _cache = null;
        _cacheTime = DateTime.MinValue;
    }
}
