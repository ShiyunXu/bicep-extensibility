// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Deployments.Extensibility.AspNetCore;

namespace Azure.Deployments.Extensibility.Hosting.Managed;

internal sealed class ExactVersionBicepExtensionResolver : IBicepExtensionResolver
{
    private readonly string extensionVersion;
    private readonly BicepExtensionRegistration registration;

    public ExactVersionBicepExtensionResolver(
        string extensionVersion,
        BicepExtensionRegistration registration)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(extensionVersion);
        ArgumentNullException.ThrowIfNull(registration);

        this.extensionVersion = extensionVersion;
        this.registration = registration;
    }

    public BicepExtensionRegistration? Resolve(string extensionVersion) =>
        string.Equals(extensionVersion, this.extensionVersion, StringComparison.Ordinal)
            ? this.registration
            : null;
}
