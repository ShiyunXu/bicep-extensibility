// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Deployments.Extensibility.AspNetCore;
using Azure.Deployments.Extensibility.AspNetCore.Extensions;
using Azure.Deployments.Extensibility.Hosting.Managed;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Microsoft.AspNetCore.Builder;

/// <summary>
/// Extension methods for mapping managed Bicep extension endpoints on a <see cref="WebApplication"/>.
/// </summary>
public static class BicepExtensionWebApplicationExtensions
{
    private const string AggregateMarkerKey = "Azure.Deployments.Extensibility.Hosting.Managed.UseBicepExtension";

    /// <summary>
    /// Installs the shared Bicep extension middleware and maps the bare extension contract routes,
    /// health services, and a fixed <c>GET /ping</c> health endpoint.
    /// </summary>
    /// <remarks>
    /// Call this method once, after registering the extension with
    /// <c>Services.AddBicepExtension(...)</c>. Arbitrary user services, middleware, and endpoints
    /// remain available and can be added before or after this call.
    /// </remarks>
    /// <exception cref="InvalidOperationException">
    /// The managed extension was not registered, the shared runtime is missing, or this aggregate
    /// was called more than once.
    /// </exception>
    public static WebApplication UseBicepExtension(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);

        ValidateSingleRegistration(app);
        ValidateSharedRuntime(app);

        // IApplicationBuilder.Properties exposes the per-application feature/property bag.
        var properties = ((IApplicationBuilder)app).Properties;

        if (properties.ContainsKey(AggregateMarkerKey))
        {
            throw new InvalidOperationException(
                $"{nameof(UseBicepExtension)} has already been called. The managed extension endpoints " +
                "and middleware are installed exactly once.");
        }

        properties[AggregateMarkerKey] = true;

        app.UseBicepExtensionMiddlewares();
        app.MapBicepExtensionEndpoints();
        app.MapGet("/ping", () => Results.Ok());

        return app;
    }

    private static void ValidateSingleRegistration(WebApplication app)
    {
        var identityCount = app.Services.GetServices<BicepExtensionIdentity>().Count();
        var resolverCount = app.Services.GetServices<IBicepExtensionResolver>().Count();

        if (identityCount != 1 || resolverCount != 1)
        {
            throw new InvalidOperationException(
                $"Exactly one managed Bicep extension must be registered. Call " +
                $"'builder.Services.{nameof(BicepExtensionHostingServiceCollectionExtensions.AddBicepExtension)}' " +
                $"before '{nameof(UseBicepExtension)}', and call it only once.");
        }
    }

    private static void ValidateSharedRuntime(WebApplication app)
    {
        // The internal handler runtime cannot be referenced directly; the base
        // MapBicepExtensionEndpoints call below already fails clearly when
        // AddBicepExtensionServices was not called. This check catches the case where a
        // caller hand-registered a resolver without the shared runtime.
        if (app.Services.GetService<BicepExtensionRuntimeMarker>() is null)
        {
            throw new InvalidOperationException(
                $"The shared Bicep extension runtime is not registered. Call " +
                $"'builder.Services.{nameof(BicepExtensionServiceCollectionExtensions.AddBicepExtensionServices)}()' " +
                $"before '{nameof(UseBicepExtension)}'.");
        }
    }
}
