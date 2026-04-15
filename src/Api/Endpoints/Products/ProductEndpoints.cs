using Api.Abstractions;
using Api.Models;
using Asp.Versioning;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Api.Endpoints.Products;

/// <summary>
/// Product CRUD endpoints demonstrating Minimal API patterns
/// with versioning, OpenAPI metadata, and typed results.
/// </summary>
public class ProductEndpoints : IEndpoint
{
    private static readonly List<Product> Products =
    [
        new(1, "Laptop", "Electronics", 999.99m),
        new(2, "Headphones", "Electronics", 149.99m),
        new(3, "Coffee Mug", "Kitchen", 12.99m)
    ];

    private static int _nextId = 4;

    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app
            .MapGroup("/api/v{version:apiVersion}/products")
            .WithTags("Products")
            .HasApiVersion(new ApiVersion(1, 0));

        group.MapGet("/", GetAll)
            .WithName("GetAllProducts")
            .WithSummary("Get all products")
            .WithDescription("Returns the full list of products in the catalog.")
            .Produces<List<Product>>();

        group.MapGet("/{id:int}", GetById)
            .WithName("GetProductById")
            .WithSummary("Get a product by ID")
            .WithDescription("Returns a single product matching the given ID.")
            .Produces<Product>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/", Create)
            .WithName("CreateProduct")
            .WithSummary("Create a new product")
            .WithDescription("Adds a new product to the catalog and returns the created resource.")
            .Produces<Product>(StatusCodes.Status201Created)
            .ProducesValidationProblem();

        group.MapPut("/{id:int}", Update)
            .WithName("UpdateProduct")
            .WithSummary("Update an existing product")
            .WithDescription("Replaces the product with the given ID.")
            .Produces<Product>()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesValidationProblem();

        group.MapDelete("/{id:int}", Delete)
            .WithName("DeleteProduct")
            .WithSummary("Delete a product")
            .WithDescription("Removes the product with the given ID from the catalog.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static Ok<List<Product>> GetAll()
    {
        return TypedResults.Ok(Products);
    }

    private static Results<Ok<Product>, NotFound<ProblemDetails>> GetById(int id)
    {
        var product = Products.FirstOrDefault(p => p.Id == id);

        if (product is null)
        {
            return TypedResults.NotFound(new ProblemDetails
            {
                Title = "Product not found",
                Detail = $"No product with ID {id} exists.",
                Status = StatusCodes.Status404NotFound
            });
        }

        return TypedResults.Ok(product);
    }

    private static CreatedAtRoute<Product> Create(CreateProductRequest request)
    {
        var product = new Product(_nextId++, request.Name, request.Category, request.Price);
        Products.Add(product);

        return TypedResults.CreatedAtRoute(product, "GetProductById", new { id = product.Id });
    }

    private static Results<Ok<Product>, NotFound<ProblemDetails>> Update(int id, CreateProductRequest request)
    {
        var index = Products.FindIndex(p => p.Id == id);

        if (index == -1)
        {
            return TypedResults.NotFound(new ProblemDetails
            {
                Title = "Product not found",
                Detail = $"No product with ID {id} exists.",
                Status = StatusCodes.Status404NotFound
            });
        }

        var updated = new Product(id, request.Name, request.Category, request.Price);
        Products[index] = updated;

        return TypedResults.Ok(updated);
    }

    private static Results<NoContent, NotFound<ProblemDetails>> Delete(int id)
    {
        var index = Products.FindIndex(p => p.Id == id);

        if (index == -1)
        {
            return TypedResults.NotFound(new ProblemDetails
            {
                Title = "Product not found",
                Detail = $"No product with ID {id} exists.",
                Status = StatusCodes.Status404NotFound
            });
        }

        Products.RemoveAt(index);

        return TypedResults.NoContent();
    }
}

/// <summary>
/// Request body for creating or updating a product.
/// </summary>
/// <param name="Name">The product display name.</param>
/// <param name="Category">The product category.</param>
/// <param name="Price">The product price in USD.</param>
public record CreateProductRequest(string Name, string Category, decimal Price);
