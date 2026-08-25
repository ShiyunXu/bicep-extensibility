// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Deployments.Extensibility.AspNetCore.Builders;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Azure.Deployments.Extensibility.Hosting.Managed;

/// <summary>
/// Extension methods for adding the Scalar API explorer to a managed Bicep extension host.
/// </summary>
public static class BicepManagedExtensionScalarExtensions
{
    /// <summary>
    /// Maps the Scalar API explorer UI and the OpenAPI specification endpoint in the Development environment.
    /// </summary>
    public static WebApplication MapManagedScalarApiExplorer(
        this WebApplication app,
        Action<OpenApiExamplesBuilder>? configureExamples = null,
        string title = Azure.Deployments.Extensibility.AspNetCore.Extensions.ScalarExtensions.DefaultTitle)
    {
        ArgumentNullException.ThrowIfNull(app);

        var identity = app.Services.GetRequiredService<BicepManagedExtensionIdentity>();

        return Azure.Deployments.Extensibility.AspNetCore.Extensions.ScalarExtensions.MapBicepScalarApiExplorer(
            app,
            configureExamples,
            title,
            [identity.Version]);
    }
}
