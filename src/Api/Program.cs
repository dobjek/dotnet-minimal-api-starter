using Api.Extensions;
using Api.Middleware;
using Asp.Versioning;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// --- Service Registration ---

// Auto-discover and register all IEndpoint implementations
builder.Services.AddEndpoints();

// API versioning via URL segment (e.g., /api/v1/products)
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
    options.ApiVersionReader = new UrlSegmentApiVersionReader();
})
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

// OpenAPI document generation
builder.Services.AddOpenApi();

// ProblemDetails + global exception handler
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var app = builder.Build();

// --- Middleware Pipeline ---

app.UseExceptionHandler();

// OpenAPI JSON document at /openapi/v1.json
app.MapOpenApi();

// Scalar interactive API reference at /scalar/v1
app.MapScalarApiReference();

// Register all discovered endpoints
app.MapEndpoints();

app.Run();
