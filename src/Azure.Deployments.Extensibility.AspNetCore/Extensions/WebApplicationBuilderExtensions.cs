// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Azure.Deployments.Extensibility.AspNetCore.Extensions;

/// <summary>
/// Internal extension methods for configuring extensibility infrastructure on <see cref="WebApplicationBuilder"/>.
/// </summary>
/// <remarks>
/// Compatibility helpers retained for the legacy <c>ExtensionApplication</c> wrapper.
/// Delete in the follow-up legacy-removal PR after consumers move to standard host integrations.
/// </remarks>
internal static class WebApplicationBuilderExtensions
{
    /// <summary>
    /// Registers extensibility infrastructure services: JSON serialization defaults,
    /// exception handling, and problem details formatting.
    /// </summary>
    public static WebApplicationBuilder AddExtensionInfrastructure(this WebApplicationBuilder builder)
    {
        builder.Services.AddBicepExtensionJsonOptions();
        builder.Services.AddBicepExtensionExceptionHandler();
        builder.Services.AddBicepExtensionProblemDetails();
        builder.Services.AddHttpContextAccessor();

        return builder;
    }
}
