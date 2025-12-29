using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Caching.Memory;
using ServerApp.Models;
using System.Collections.Generic;

var builder = WebApplication.CreateBuilder(args);

// Add CORS services so we can allow the Blazor client to call this API from another origin
builder.Services.AddCors();
// Add in-memory caching for simple optimization
builder.Services.AddMemoryCache();

var app = builder.Build();

// Allow any origin/method/header for development. Tighten in production.
app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

// Get the IMemoryCache instance
var cache = app.Services.GetRequiredService<IMemoryCache>();

app.MapGet("/api/productlist", () =>
{
    const string cacheKey = "product_list";

    if (!cache.TryGetValue(cacheKey, out IEnumerable<Product>? products))
    {
        var list = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 1200.50, Stock = 25, Category = new Category { Id = 101, Name = "Electronics" } },
            new Product { Id = 2, Name = "Headphones", Price = 50.00, Stock = 100, Category = new Category { Id = 102, Name = "Accessories" } }
        };

        var cacheEntryOptions = new MemoryCacheEntryOptions()
            .SetSlidingExpiration(TimeSpan.FromMinutes(5));

        cache.Set(cacheKey, list as IEnumerable<Product>, cacheEntryOptions);
        products = list;
    }

    return Results.Ok(products);
});
app.Run();
