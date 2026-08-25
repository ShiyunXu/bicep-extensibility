// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Deployments.Extensibility.AspNetCore;
using Azure.Deployments.Extensibility.Core.V2.Contracts;
using Azure.Deployments.Extensibility.Core.V2.Contracts.Handlers;
using Azure.Deployments.Extensibility.Core.V2.Contracts.Models;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using System.Reflection.Emit;
using System.Text.Json.Nodes;
using Xunit;

namespace Azure.Deployments.Extensibility.Hosting.Managed.Tests.Unit;

public class BicepExtensionRegistrationTests
{
    [Fact]
    public void AddBicepExtension_WithoutIdentityMetadata_Throws()
    {
        var services = new ServiceCollection();
        var assembly = CreateAssembly(name: null, version: null);

        var action = () => services.AddBicepExtension(assembly, extension => extension.AddHandler<GetHandler>());

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("*ExtensionName*ExtensionVersion*");
    }

    [Fact]
    public void AddBicepExtension_WithoutVersionMetadata_Throws()
    {
        var services = new ServiceCollection();
        var assembly = CreateAssembly(name: "Contoso.Widget", version: null);

        var action = () => services.AddBicepExtension(assembly, extension => extension.AddHandler<GetHandler>());

        action.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void AddBicepExtension_WithoutNameMetadata_Throws()
    {
        var services = new ServiceCollection();
        var assembly = CreateAssembly(name: null, version: "1.0.0");

        var action = () => services.AddBicepExtension(assembly, extension => extension.AddHandler<GetHandler>());

        action.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void AddBicepExtension_WithIdentityMetadata_RegistersIdentityAndResolver()
    {
        var services = new ServiceCollection();

        services.AddBicepExtension(
            CreateAssembly(name: "Contoso.Widget", version: "1.0.0"),
            extension => extension.AddHandler<GetHandler>());

        using var serviceProvider = services.BuildServiceProvider();

        var identity = serviceProvider.GetRequiredService<BicepExtensionIdentity>();
        identity.Name.Should().Be("Contoso.Widget");
        identity.Version.Should().Be("1.0.0");

        serviceProvider.GetServices<IBicepExtensionResolver>().Should().ContainSingle();
        serviceProvider.GetServices<BicepExtensionRegistration>().Should().ContainSingle();
    }

    [Fact]
    public void AddBicepExtension_CalledTwice_Throws()
    {
        var services = new ServiceCollection();
        var assembly = CreateAssembly(name: "Contoso.Widget", version: "1.0.0");
        services.AddBicepExtension(assembly, extension => extension.AddHandler<GetHandler>());

        var action = () => services.AddBicepExtension(assembly, extension => extension.AddHandler<GetHandler>());

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("*only once*");
    }

    [Fact]
    public void Resolver_WithExactVersionMatch_ReturnsRegistration()
    {
        var services = new ServiceCollection();
        services.AddBicepExtension(
            CreateAssembly(name: "Contoso.Widget", version: "1.0.0"),
            extension => extension.AddHandler<GetHandler>());
        using var serviceProvider = services.BuildServiceProvider();
        var resolver = serviceProvider.GetRequiredService<IBicepExtensionResolver>();

        resolver.Resolve("1.0.0").Should().BeSameAs(serviceProvider.GetRequiredService<BicepExtensionRegistration>());
    }

    [Theory]
    [InlineData("2.0.0")]               // different version
    [InlineData("1.0.0.0")]             // different shape
    [InlineData("v1.0.0")]              // prefixed
    [InlineData("1.0.0 ")]              // trailing whitespace
    [InlineData("not-a-version")]       // malformed
    [InlineData("")]                    // empty
    public void Resolver_WithVersionMismatch_ReturnsNull(string extensionVersion)
    {
        var services = new ServiceCollection();
        services.AddBicepExtension(
            CreateAssembly(name: "Contoso.Widget", version: "1.0.0"),
            extension => extension.AddHandler<GetHandler>());
        using var serviceProvider = services.BuildServiceProvider();
        var resolver = serviceProvider.GetRequiredService<IBicepExtensionResolver>();

        // The resolver compares ordinally and never parses the route version as a range.
        resolver.Resolve(extensionVersion).Should().BeNull();
    }

    internal static Assembly CreateAssembly(string? name, string? version)
    {
        var assemblyName = new AssemblyName($"ManagedTestAssembly_{Guid.NewGuid():N}");
        var assemblyBuilder = AssemblyBuilder.DefineDynamicAssembly(assemblyName, AssemblyBuilderAccess.Run);

        if (name is not null)
        {
            assemblyBuilder.SetCustomAttribute(new CustomAttributeBuilder(
                typeof(AssemblyMetadataAttribute).GetConstructor([typeof(string), typeof(string)])!,
                ["BicepExtension.Name", name]));
        }

        if (version is not null)
        {
            assemblyBuilder.SetCustomAttribute(new CustomAttributeBuilder(
                typeof(AssemblyMetadataAttribute).GetConstructor([typeof(string), typeof(string)])!,
                ["BicepExtension.Version", version]));
        }

        return assemblyBuilder;
    }

    private sealed class GetHandler : IResourceGetHandler
    {
        public Task<OneOf<Resource?, ErrorResponse>> HandleAsync(
            ResourceReference request,
            CancellationToken cancellationToken) =>
            Task.FromResult<OneOf<Resource?, ErrorResponse>>(new Resource
            {
                Type = request.Type,
                Identifiers = request.Identifiers,
                Properties = new JsonObject { ["name"] = "example" },
            });
    }
}
