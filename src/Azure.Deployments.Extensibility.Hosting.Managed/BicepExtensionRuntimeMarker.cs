// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

namespace Azure.Deployments.Extensibility.Hosting.Managed;

/// <summary>
/// Marker registered by <c>AddBicepExtension</c> so the host aggregate can verify that the shared
/// runtime was installed for the same registration call.
/// </summary>
internal sealed class BicepExtensionRuntimeMarker
{
}
