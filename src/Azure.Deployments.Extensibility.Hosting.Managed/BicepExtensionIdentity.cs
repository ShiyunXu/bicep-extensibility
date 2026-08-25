// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

namespace Azure.Deployments.Extensibility.Hosting.Managed;

/// <summary>
/// Identifies the extension name and exact version hosted by a managed extension process.
/// </summary>
public sealed class BicepExtensionIdentity
{
    internal BicepExtensionIdentity(string name, string version)
    {
        this.Name = name;
        this.Version = version;
    }

    /// <summary>
    /// The extension name, for example <c>MyCompany.MyExtension</c>.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// The exact extension version served by this process, for example <c>1.0.0</c>.
    /// Managed extensions host one version per process; version ranges are not supported.
    /// </summary>
    public string Version { get; }

    /// <inheritdoc />
    public override string ToString() => $"{this.Name}@{this.Version}";
}
