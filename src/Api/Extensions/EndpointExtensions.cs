using System.Reflection;
using Api.Abstractions;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Api.Extensions;

/// <summary>
/// Extension methods for auto-discovering and registering <see cref="IEndpoint"/> implementations.
/// </summary>
public static class EndpointExtensions
{
    /// <summary>
    /// Scans the executing assembly for all <see cref="IEndpoint"/> implementations
    /// and registers them as transient services.
    /// </summary>
    public static IServiceCollection AddEndpoints(this IServiceCollection services)
    {
        var endpointTypes = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => t is { IsAbstract: false, IsInterface: false }
                        && typeof(IEndpoint).IsAssignableFrom(t));

        foreach (var type in endpointTypes)
        {
            services.TryAddEnumerable(
                ServiceDescriptor.Transient(typeof(IEndpoint), type));
        }

        return services;
    }

    /// <summary>
    /// Resolves all registered <see cref="IEndpoint"/> implementations from DI
    /// and invokes <see cref="IEndpoint.MapEndpoint"/> on each.
    /// </summary>
    public static WebApplication MapEndpoints(this WebApplication app)
    {
        var endpoints = app.Services.GetRequiredService<IEnumerable<IEndpoint>>();

        foreach (var endpoint in endpoints)
        {
            endpoint.MapEndpoint(app);
        }

        return app;
    }
}
