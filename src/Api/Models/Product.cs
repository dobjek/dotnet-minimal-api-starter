namespace Api.Models;

/// <summary>
/// Represents a product in the catalog.
/// </summary>
/// <param name="Id">The unique product identifier.</param>
/// <param name="Name">The product display name.</param>
/// <param name="Category">The product category.</param>
/// <param name="Price">The product price in USD.</param>
public record Product(int Id, string Name, string Category, decimal Price);
