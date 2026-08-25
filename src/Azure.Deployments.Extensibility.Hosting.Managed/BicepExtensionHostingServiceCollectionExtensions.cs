// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Deployments.Extensibility.AspNetCore;
using Azure.Deployments.Extensibility.Hosting.Managed;
using Azure.Deployments.Extensibility.Hosting.Managed.Handlers;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Reflection;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Extension methods for hosting a managed (third-party) Bicep extension on ASP.NET Core.
/// </summary>
public static class BicepExtensionHostingServiceCollectionExtensions
{
    /// <summary>
    /// Registers a managed Bicep extension that serves exactly one extension version.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The extension name and version are read from assembly metadata emitted by the
    /// <c>Azure.Deployments.Extensibility.Hosting.Managed</c> package from the extension project's
    /// MSBuild properties:
    /// </para>
    /// <code>
    /// &lt;PropertyGroup&gt;
    ///   &lt;ExtensionName&gt;MyCompany.MyExtension&lt;/ExtensionName&gt;
    ///   &lt;ExtensionVersion&gt;1.0.0&lt;/ExtensionVersion&gt;
    /// &lt;/PropertyGroup&gt;
    /// </code>
    /// <para>
    /// A managed extension hosts one exact version per process. Version ranges are not supported.
    /// Call this method exactly once.
    /// </para>
    /// </remarks>
    /// <exception cref="InvalidOperationException">
    /// The extension identity metadata is missing or incomplete, or a managed extension is already
    /// registered.
    /// </exception>
    public static IServiceCollection AddBicepExtension(
        this IServiceCollection services,
        Action<IBicepExtensionBuilder> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        var entryAssembly = Assembly.GetEntryAssembly()
            ?? throw new InvalidOperationException(
                "The entry assembly could not be determined. Managed Bicep extensions must run as an executable.");

        return services.AddBicepExtension(entryAssembly, configure);
    }

    /// <summary>
    /// Registers a managed Bicep extension that serves exactly one extension version, reading the
    /// extension identity from <paramref name="entryAssembly"/>.
    /// </summary>
    /// <inheritdoc cref="AddBicepExtension(IServiceCollection, Action{IBicepExtensionBuilder})"/>
    public static IServiceCollection AddBicepExtension(
        this IServiceCollection services,
        Assembly entryAssembly,
        Action<IBicepExtensionBuilder> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(entryAssembly);
        ArgumentNullException.ThrowIfNull(configure);

        var identity = ReadExtensionIdentity(entryAssembly);

        if (services.Any(descriptor =>
            descriptor.ServiceType == typeof(BicepExtensionIdentity) ||
            descriptor.ServiceType == typeof(BicepExtensionRegistration) ||
            descriptor.ServiceType == typeof(IBicepExtensionResolver)))
        {
            throw new InvalidOperationException(
                $"A Bicep extension is already registered. A managed extension process hosts exactly one extension " +
                $"version; call {nameof(AddBicepExtension)} only once.");
        }

        var registration = BicepExtensionRegistration.Create(services, configure);

        services.AddSingleton(identity);
        services.AddSingleton(registration);
        services.AddSingleton<IBicepExtensionResolver>(new ExactVersionBicepExtensionResolver(identity, registration));
        services.AddSingleton<IBicepExtensionApiVersionProvider>(new ExactVersionBicepExtensionApiVersionProvider(identity));

        // Marks that AddBicepExtension ran, so UseBicepExtension can fail clearly when the shared
        // runtime (AddBicepExtensionServices) was forgotten.
        services.TryAddSingleton<BicepExtensionRuntimeMarker>();

        return services;
    }

    internal static BicepExtensionIdentity ReadExtensionIdentity(Assembly entryAssembly)
    {
        var name = entryAssembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .SingleOrDefault(attribute => string.Equals(attribute.Key, "BicepExtension.Name", StringComparison.Ordinal))
            ?.Value;

        var version = entryAssembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .SingleOrDefault(attribute => string.Equals(attribute.Key, "BicepExtension.Version", StringComparison.Ordinal))
            ?.Value;

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(version))
        {
            throw new InvalidOperationException(
                $"Assembly '{entryAssembly.GetName().Name}' is missing extension identity metadata. " +
                $"Set the 'ExtensionName' and 'ExtensionVersion' MSBuild properties in the extension project file. " +
                $"The Azure.Deployments.Extensibility.Hosting.Managed package emits them as assembly metadata " +
                $"('BicepExtension.Name' and 'BicepExtension.Version').");
        }

        return new BicepExtensionIdentity(name, version);
    }
}
