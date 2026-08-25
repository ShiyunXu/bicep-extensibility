// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Deployments.Extensibility.AspNetCore;
using Azure.Deployments.Extensibility.Hosting.Managed;
using Azure.Deployments.Extensibility.Core.V2.Contracts;
using Azure.Deployments.Extensibility.Core.V2.Contracts.Handlers;
using Azure.Deployments.Extensibility.Core.V2.Contracts.Models;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json.Nodes;
using Xunit;

namespace Azure.Deployments.Extensibility.Hosting.Managed.Tests.Unit;

public class ExactVersionBicepExtensionResolverTests
{
    [Fact]
    public void Resolve_WithExactOrdinalMatch_ReturnsRegistration()
    {
        var services = new ServiceCollection();
        var registration = BicepExtensionRegistration.Create(services, extension => extension
            .AddHandler<StubGetHandler>());
        var resolver = new ExactVersionBicepExtensionResolver("1.0.0", registration);

        var resolved = resolver.Resolve("1.0.0");

        resolved.Should().BeSameAs(registration);
    }

    [Theory]
    [InlineData("1.0")]
    [InlineData("1.0.0 ")]
    [InlineData("1.0.0-preview")]
    [InlineData("1.*.*")]
    public void Resolve_WithNonExactMatch_ReturnsNull(string extensionVersion)
    {
        var services = new ServiceCollection();
        var registration = BicepExtensionRegistration.Create(services, extension => extension
            .AddHandler<StubGetHandler>());
        var resolver = new ExactVersionBicepExtensionResolver("1.0.0", registration);

        var resolved = resolver.Resolve(extensionVersion);

        resolved.Should().BeNull();
    }

    private sealed class StubGetHandler : IResourceGetHandler
    {
        public Task<OneOf<Resource?, ErrorResponse>> HandleAsync(
            ResourceReference request,
            CancellationToken cancellationToken) =>
            Task.FromResult<OneOf<Resource?, ErrorResponse>>((Resource?)new Resource
            {
                Type = request.Type,
                Identifiers = new JsonObject(),
                Properties = new JsonObject(),
            });
    }
}
