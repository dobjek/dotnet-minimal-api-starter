# .NET Minimal API Starter

A clean, production-ready starter template for .NET 10 Minimal APIs featuring API versioning, interactive documentation, auto-discovered endpoints, and structured error handling.

## What's Included

- **Minimal API** with clean endpoint organization
- **API Versioning** via URL segments (`/api/v1/...`)
- **Scalar** interactive API reference (OpenAPI/Swagger alternative)
- **IEndpoint auto-discovery** -- add a class, implement the interface, it's registered automatically
- **GlobalExceptionHandler** with RFC 9457 ProblemDetails responses
- **Typed results** for compile-time endpoint response safety

## Quick Start

```bash
cd src/Api
dotnet run
```

Then open:
- **Scalar API Reference**: https://localhost:5001/scalar/v1
- **OpenAPI JSON**: https://localhost:5001/openapi/v1.json

## Project Structure

```
dotnet-minimal-api-starter/
├── src/
│   └── Api/
│       ├── Program.cs                          # Composition root
│       ├── Abstractions/
│       │   └── IEndpoint.cs                    # Endpoint marker interface
│       ├── Extensions/
│       │   └── EndpointExtensions.cs           # Assembly scanning + DI registration
│       ├── Endpoints/
│       │   └── Products/
│       │       └── ProductEndpoints.cs         # Full CRUD example
│       ├── Models/
│       │   └── Product.cs                      # Domain record
│       ├── Middleware/
│       │   └── GlobalExceptionHandler.cs       # Exception -> ProblemDetails
│       └── appsettings.json
├── MinimalApiStarter.sln
└── README.md
```

## Key Patterns

### Endpoint Auto-Discovery

Any class implementing `IEndpoint` is automatically discovered and registered at startup. No manual wiring required -- just add a new file:

```csharp
public class OrderEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v{version:apiVersion}/orders")
            .WithTags("Orders")
            .HasApiVersion(new ApiVersion(1, 0));

        group.MapGet("/", () => TypedResults.Ok(new List<Order>()));
    }
}
```

### API Versioning

Routes use URL segment versioning. The version placeholder is automatically substituted by the API Explorer:

```
GET /api/v1/products
GET /api/v2/products    # when you add v2 endpoints
```

### Global Error Handling

All unhandled exceptions are caught and returned as ProblemDetails. Stack traces are included only in Development:

```json
{
  "status": 500,
  "title": "Internal Server Error",
  "detail": "An unexpected error occurred.",
  "instance": "GET /api/v1/products/999"
}
```

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

## License

MIT

---

Built by [Eugene Dobrenko](https://github.com/dobjek)
