# InventoryHub — FullStackApp (Client + Server)

This workspace contains the front-end (Blazor WebAssembly) and back-end (Minimal API) pieces for the InventoryHub exercises.

Files added/modified:
- `ServerApp/Program.cs` — Minimal API with CORS and `/api/productlist` returning nested `Category` objects and using `IMemoryCache`.
- `ServerApp/Models/Product.cs`, `ServerApp/Models/Category.cs` — typed server models.
- `ClientApp/Program.cs` — Blazor WebAssembly bootstrap registering `HttpClient` and `ProductService`.
- `ClientApp/Pages/FetchProducts.razor` — page that fetches `/api/productlist`, deserializes JSON, handles errors, and displays products.
- `ClientApp/Models/*` and `ClientApp/Services/ProductService.cs` — client DTOs and caching service.

Quick setup & run (PowerShell):

1. If you haven't added the projects to the solution, run:

```powershell
cd "C:\Users\expre\Documents\C# Programming\FullStackApp"
dotnet new blazorwasm -n ClientApp
dotnet new webapi -n ServerApp
dotnet new sln -n FullStackSolution
dotnet sln FullStackSolution.sln add ClientApp\ClientApp.csproj ServerApp\ServerApp.csproj
```

2. Start the server:

```powershell
cd "C:\Users\expre\Documents\C# Programming\FullStackApp\ServerApp"
dotnet run
```

3. Start the client in a separate terminal:

```powershell
cd "C:\Users\expre\Documents\C# Programming\FullStackApp\ClientApp"
dotnet run
```

4. Open the client URL shown in the second terminal and navigate to `/fetchproducts` or click Products in the app menu.

Notes:
- The server currently allows any origin (CORS) for development. Restrict this in production.
- If you added projects with `dotnet new`, the solution needs the projects added with `dotnet sln add` as shown above.
