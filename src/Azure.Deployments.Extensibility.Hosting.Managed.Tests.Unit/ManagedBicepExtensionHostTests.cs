// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Deployments.Extensibility.AspNetCore;
using Azure.Deployments.Extensibility.Hosting.Managed;
using Azure.Deployments.Extensibility.Core.V2.Contracts;
using Azure.Deployments.Extensibility.Core.V2.Contracts.Handlers;
using Azure.Deployments.Extensibility.Core.V2.Contracts.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Xunit;

namespace Azure.Deployments.Extensibility.Hosting.Managed.Tests.Unit;

public class ManagedBicepExtensionHostTests
{
    private static readonly BicepManagedExtensionIdentity Identity = new("Test.Extension", "1.0.0");

    [Fact]
    public void AddBicepExtension_WhenCalledTwice_Throws()
    {
        var builder = WebApplication.CreateBuilder();
        builder.AddBicepExtension(Identity, extension => extension.AddHandler<StubGetHandler>());

        var action = () => builder.AddBicepExtension(Identity, extension => extension.AddHandler<StubGetHandler>());

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("*only once*");
    }

    [Fact]
    public void AddBicepExtension_WithExistingResolver_Throws()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Services.AddSingleton<IBicepExtensionResolver>(new EmptyResolver());

        var action = () => builder.AddBicepExtension(Identity, extension => extension.AddHandler<StubGetHandler>());

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("*Remove the existing resolver*");
    }

    [Fact]
    public void MapBicepExtension_WithoutAddBicepExtension_Throws()
    {
        using var app = WebApplication.CreateBuilder().Build();

        var action = () => app.MapBicepExtension();

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("*AddBicepExtension*");
    }

    [Fact]
    public void MapBicepExtension_WhenCalledTwice_Throws()
    {
        var builder = WebApplication.CreateBuilder();
        builder.AddBicepExtension(Identity, extension => extension.AddHandler<StubGetHandler>());
        using var app = builder.Build();
        app.MapBicepExtension();

        var action = () => app.MapBicepExtension();

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("*only once*");
    }

    [Fact]
    public async Task MapBicepExtension_MapsPingAndContractEndpoints()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.AddBicepExtension(Identity, extension => extension
            .ForResourceType("Widget", resourceType => resourceType.AddHandler<StubGetHandler>()));
        await using var app = builder.Build();
        app.MapBicepExtension();
        await app.StartAsync();
        var client = app.GetTestClient();
        AddRequiredHeaders(client);

        var pingResponse = await client.GetAsync("/ping");
        var getResponse = await client.PostAsJsonAsync(
            "/1.0.0/resource/get",
            new ResourceReference
            {
                Type = "Widget",
                Identifiers = new JsonObject { ["name"] = "example" },
            });

        pingResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var resource = await getResponse.Content.ReadFromJsonAsync<Resource>();
        resource.Should().NotBeNull();
        resource!.Type.Should().Be("Widget");
    }

    [Fact]
    public async Task MapBicepExtension_WithMismatchedVersion_ReturnsUnsupportedVersion()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.AddBicepExtension(Identity, extension => extension.AddHandler<StubGetHandler>());
        await using var app = builder.Build();
        app.MapBicepExtension();
        await app.StartAsync();
        var client = app.GetTestClient();
        AddRequiredHeaders(client);

        var response = await client.PostAsJsonAsync(
            "/1.0.1/resource/get",
            new ResourceReference
            {
                Type = "Widget",
                Identifiers = new JsonObject { ["name"] = "example" },
            });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        error.Should().NotBeNull();
        error!.Error.Code.Should().Be("UnsupportedExtensionVersion");
    }

    [Fact]
    public async Task MapBicepExtension_PreservesUserServicesMiddlewareAndEndpoints()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton(new CustomService("available"));
        builder.AddBicepExtension(Identity, extension => extension.AddHandler<StubGetHandler>());
        await using var app = builder.Build();
        app.Use(async (context, next) =>
        {
            context.Response.Headers["x-custom-middleware"] = "present";
            await next(context);
        });
        app.MapGet("/custom", (CustomService service) => service.Value);
        app.MapBicepExtension();
        await app.StartAsync();
        var client = app.GetTestClient();

        var response = await client.GetAsync("/custom");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Headers.GetValues("x-custom-middleware").Should().Contain("present");
        (await response.Content.ReadAsStringAsync()).Should().Be("available");
    }

    [Fact]
    public async Task MapManagedScalarApiExplorer_MapsOpenApiDocumentWithManagedVersion()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Environment.EnvironmentName = Environments.Development;
        builder.WebHost.UseTestServer();
        builder.AddBicepExtension(Identity, extension => extension.AddHandler<StubGetHandler>());
        await using var app = builder.Build();
        app.MapManagedScalarApiExplorer(title: "Test Extension API");
        app.MapBicepExtension();
        await app.StartAsync();
        var client = app.GetTestClient();

        var response = await client.GetAsync("/openapi/v2.json");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var openApiJson = await response.Content.ReadAsStringAsync();
        openApiJson.Should().Contain("Test Extension API");
        openApiJson.Should().Contain(Identity.Version);
    }

    private sealed class EmptyResolver : IBicepExtensionResolver
    {
        public BicepExtensionRegistration? Resolve(string extensionVersion) => null;
    }

    private sealed record CustomService(string Value);

    private static void AddRequiredHeaders(HttpClient client)
    {
        client.DefaultRequestHeaders.Add("x-ms-client-request-id", "00000000-0000-0000-0000-000000000001");
        client.DefaultRequestHeaders.Add("x-ms-correlation-request-id", "00000000-0000-0000-0000-000000000002");
    }

    private sealed class StubGetHandler : IResourceGetHandler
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
