// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Deployments.Extensibility.AspNetCore.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Azure.Deployments.Extensibility.Hosting.Managed;

/// <summary>
/// Extension methods for mapping a managed Bicep extension host.
/// </summary>
public static class BicepManagedExtensionWebApplicationExtensions
{
    /// <summary>
    /// Adds the shared Bicep extension middleware, maps the Bicep extension contract endpoints, and maps
    /// the managed host health endpoint at <c>GET /ping</c>.
    /// </summary>
    public static WebApplication MapBicepExtension(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);

        if (app.Services.GetService<ManagedBicepExtensionMarker>() is not { } marker)
        {
            throw new InvalidOperationException(
                $"Call {nameof(BicepManagedExtensionWebApplicationBuilderExtensions.AddBicepExtension)} before mapping a managed Bicep extension host.");
        }

        if (!marker.TryMarkMapped())
        {
            throw new InvalidOperationException(
                $"Call {nameof(MapBicepExtension)} only once for a managed Bicep extension host.");
        }

        app.UseBicepExtensionMiddlewares();
        app.MapBicepExtensionEndpoints();
        app.MapGet("/ping", GetPingAsync).ExcludeFromDescription();

        return app;
    }

    private static async Task<IResult> GetPingAsync(
        HealthCheckService healthCheckService,
        CancellationToken cancellationToken)
    {
        var report = await healthCheckService.CheckHealthAsync(cancellationToken);
        var statusCode = report.Status == HealthStatus.Unhealthy
            ? StatusCodes.Status503ServiceUnavailable
            : StatusCodes.Status200OK;

        return Results.Text(report.Status.ToString(), statusCode: statusCode);
    }
}
