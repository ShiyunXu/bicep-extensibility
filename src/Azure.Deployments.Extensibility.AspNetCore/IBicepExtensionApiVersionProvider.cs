// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

namespace Azure.Deployments.Extensibility.AspNetCore;

/// <summary>
/// Supplies the extension versions advertised by the Scalar API explorer's version dropdown.
/// Hosting SDKs register an implementation so the explorer can default to the hosted versions
/// without each SDK exposing its own explorer mapping method.
/// </summary>
public interface IBicepExtensionApiVersionProvider
{
    /// <summary>
    /// The extension versions to show as examples in the explorer, for example <c>["1.0.0"]</c>.
    /// </summary>
    IReadOnlyList<string> GetExtensionVersions();
}
