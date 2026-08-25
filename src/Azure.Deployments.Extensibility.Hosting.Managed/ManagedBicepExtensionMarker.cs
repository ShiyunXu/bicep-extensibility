// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

namespace Azure.Deployments.Extensibility.Hosting.Managed;

internal sealed class ManagedBicepExtensionMarker
{
    private int mapped;

    public bool TryMarkMapped() => Interlocked.Exchange(ref this.mapped, 1) == 0;
}
