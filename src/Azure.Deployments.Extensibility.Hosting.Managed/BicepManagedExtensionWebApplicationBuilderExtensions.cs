// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Deployments.Extensibility.AspNetCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Azure.Deployments.Extensibility.Hosting.Managed;

/// <summary>
/// Extension methods for configuring a managed Bicep extension host.
/// </summary>
public static class BicepManagedExtensionWebApplicationBuilderExtensions
{
    /// <summary>
    /// Registers the managed Bicep extension host services and one exact-version handler registration.
    /// </summary>
    public static WebApplicationBuilder AddBicepExtension(
        this WebApplicationBuilder builder,
        Action<IBicepExtensionBuilder> configure)
    {
        ArgumentNullException.ThrowIfNull(builder);

        var entryAssembly = Assembly.GetEntryAssembly()
            ?? throw new InvalidOperationException("The managed Bicep extension host could not determine the entry assembly.");

        return builder.AddBicepExtension(BicepManagedExtensionIdentity.FromAssembly(entryAssembly), configure);
    }

    internal static WebApplicationBuilder AddBicepExtension(
        this WebApplicationBuilder builder,
        BicepManagedExtensionIdentity identity,
        Action<IBicepExtensionBuilder> configure)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(identity);
        ArgumentNullException.ThrowIfNull(configure);

        if (builder.Services.Any(descriptor => descriptor.ServiceType == typeof(ManagedBicepExtensionMarker)))
        {
            throw new InvalidOperationException(
                $"Call {nameof(AddBicepExtension)} only once for a managed Bicep extension host.");
        }

        if (builder.Services.Any(descriptor => descriptor.ServiceType == typeof(IBicepExtensionResolver)))
        {
            throw new InvalidOperationException(
                $"The managed Bicep extension host registers {nameof(IBicepExtensionResolver)}. Remove the existing resolver registration before calling {nameof(AddBicepExtension)}.");
        }

        builder.Services.AddBicepExtensionServices();
        builder.Services.AddHealthChecks();

        var registration = BicepExtensionRegistration.Create(builder.Services, configure);

        builder.Services.AddSingleton(identity);
        builder.Services.AddSingleton<IBicepExtensionResolver>(
            new ExactVersionBicepExtensionResolver(identity.Version, registration));
        builder.Services.AddSingleton<ManagedBicepExtensionMarker>();

        return builder;
    }
}
