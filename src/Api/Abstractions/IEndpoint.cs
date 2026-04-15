namespace Api.Abstractions;

/// <summary>
/// Marker interface for endpoint definitions.
/// Implement this interface to auto-register endpoints via assembly scanning.
/// </summary>
public interface IEndpoint
{
    /// <summary>
    /// Maps the endpoint routes to the application's endpoint route builder.
    /// </summary>
    /// <param name="app">The endpoint route builder to register routes on.</param>
    void MapEndpoint(IEndpointRouteBuilder app);
}
