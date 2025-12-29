using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ClientApp;
using ClientApp.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configure HttpClient. When developing locally, point the client HttpClient to the API server URL
// so calls to `/api/...` go to the API instead of the dev server which serves static files.
var apiBaseAddress = builder.HostEnvironment.IsDevelopment()
	? new Uri("http://localhost:5202") // update if your API runs on a different port
	: new Uri(builder.HostEnvironment.BaseAddress);

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = apiBaseAddress });

// Register ProductService for fetching/caching products on the client.
builder.Services.AddScoped<ProductService>();

await builder.Build().RunAsync();
