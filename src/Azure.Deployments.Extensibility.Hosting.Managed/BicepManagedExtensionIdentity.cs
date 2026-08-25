// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Reflection;

namespace Azure.Deployments.Extensibility.Hosting.Managed;

/// <summary>
/// Identifies a managed Bicep extension process.
/// </summary>
public sealed class BicepManagedExtensionIdentity
{
    internal const string NameMetadataKey = "BicepExtensionName";
    internal const string VersionMetadataKey = "BicepExtensionVersion";

    /// <summary>
    /// Creates a managed extension identity.
    /// </summary>
    public BicepManagedExtensionIdentity(string name, string version)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(version);

        this.Name = name;
        this.Version = version;
    }

    /// <summary>
    /// Gets the extension name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the exact extension version served by this process.
    /// </summary>
    public string Version { get; }

    internal static BicepManagedExtensionIdentity FromAssembly(Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);

        return new BicepManagedExtensionIdentity(
            GetRequiredMetadata(assembly, NameMetadataKey, "BicepExtensionName"),
            GetRequiredMetadata(assembly, VersionMetadataKey, "BicepExtensionVersion"));
    }

    private static string GetRequiredMetadata(Assembly assembly, string metadataKey, string propertyName)
    {
        var values = assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .Where(attribute => string.Equals(attribute.Key, metadataKey, StringComparison.Ordinal))
            .Select(attribute => attribute.Value)
            .ToArray();

        if (values.Length > 1)
        {
            throw new InvalidOperationException(
                $"Assembly '{assembly.GetName().Name}' contains multiple '{metadataKey}' metadata values.");
        }

        if (values.SingleOrDefault() is not { } value || string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException(
                $"The managed Bicep extension host requires assembly metadata '{metadataKey}'. Set the '{propertyName}' MSBuild property in the extension project.");
        }

        return value;
    }
}
