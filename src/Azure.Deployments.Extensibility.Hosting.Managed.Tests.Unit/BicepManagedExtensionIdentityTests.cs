// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Deployments.Extensibility.Hosting.Managed;
using FluentAssertions;
using Xunit;

namespace Azure.Deployments.Extensibility.Hosting.Managed.Tests.Unit;

public class BicepManagedExtensionIdentityTests
{
    [Fact]
    public void FromAssembly_WithMissingMetadata_Throws()
    {
        var action = () => BicepManagedExtensionIdentity.FromAssembly(typeof(string).Assembly);

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("*BicepExtensionName*");
    }
}
