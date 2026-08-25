// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Deployments.Extensibility.AspNetCore;

namespace Azure.Deployments.Extensibility.Hosting.Managed.Handlers;

/// <summary>
/// Resolves the single immutable extension registration when the incoming route version matches
/// the hosted extension version exactly, using an ordinal string comparison. The route version is
/// never parsed as a semantic version or evaluated as a range.
/// </summary>
internal sealed class ExactVersionBicepExtensionResolver : IBicepExtensionResolver
{
    private readonly BicepExtensionIdentity identity;
    private readonly BicepExtensionRegistration registration;

    public ExactVersionBicepExtensionResolver(BicepExtensionIdentity identity, BicepExtensionRegistration registration)
    {
        this.identity = identity;
        this.registration = registration;
    }

    public BicepExtensionRegistration? Resolve(string extensionVersion) =>
        string.Equals(extensionVersion, this.identity.Version, StringComparison.Ordinal)
            ? this.registration
            : null;
}

/// <summary>
/// Advertises the single hosted extension version to the shared Scalar API explorer.
/// </summary>
internal sealed class ExactVersionBicepExtensionApiVersionProvider : IBicepExtensionApiVersionProvider
{
    private readonly BicepExtensionIdentity identity;

    public ExactVersionBicepExtensionApiVersionProvider(BicepExtensionIdentity identity)
    {
        this.identity = identity;
    }

    public IReadOnlyList<string> GetExtensionVersions() => [this.identity.Version];
}
