// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Deployments.Extensibility.AspNetCore.Extensions;
using Azure.Deployments.Extensibility.Core.V2.Contracts;
using Azure.Deployments.Extensibility.Core.V2.Contracts.Handlers;
using Azure.Deployments.Extensibility.Core.V2.Contracts.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Xunit;

namespace Azure.Deployments.Extensibility.Hosting.Managed.Tests.Unit;

public class BicepExtensionHostingTests
{
    [Fact]
    public void UseBicepExtension_WithoutRegistration_Throws()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Services.AddBicepExtensionServices();
        using var app = builder.Build();

        var action = () => app.UseBicepExtension();

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("*AddBicepExtension*");
    }

    [Fact]
    public void UseBicepExtension_WithoutSharedServices_Throws()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Services.AddBicepExtension(
            BicepExtensionRegistrationTests.CreateAssembly("Contoso.Widget", "1.0.0"),
            extension => extension.AddHandler<GetHandler>());
        using var app = builder.Build();

        var action = () => app.UseBicepExtension();

        // The base MapBicepExtensionEndpoints runtime guard surfaces the missing shared runtime.
        action.Should().Throw<InvalidOperationException>()
            .WithMessage("*AddBicepExtensionHandlerRuntime*");
    }

    [Fact]
    public void UseBicepExtension_CalledTwice_Throws()
    {
        var builder = CreateBuilder();
        using var app = builder.Build();
        app.UseBicepExtension();

        var action = () => app.UseBicepExtension();

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("*already been called*");
    }

    [Fact]
    public async Task UseBicepExtension_MapsPingEndpoint()
    {
        var builder = CreateBuilder();
        await using var app = builder.Build();
        app.UseBicepExtension();
        await app.StartAsync();
        var client = app.GetTestClient();

        var response = await client.GetAsync("/ping");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task UseBicepExtension_WithExactVersion_DispatchesRequest()
    {
        var builder = CreateBuilder();
        await using var app = builder.Build();
        app.UseBicepExtension();
        await app.StartAsync();
        var client = app.GetTestClient();
        client.DefaultRequestHeaders.Add("x-ms-client-request-id", "00000000-0000-0000-0000-000000000001");
        client.DefaultRequestHeaders.Add("x-ms-correlation-request-id", "00000000-0000-0000-0000-000000000002");

        var response = await client.PostAsJsonAsync(
            "/1.0.0/resource/get",
            new ResourceReference
            {
                Type = "Widget",
                Identifiers = new JsonObject { ["name"] = "example" },
            });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var resource = await response.Content.ReadFromJsonAsync<Resource>();
        resource.Should().NotBeNull();
        resource!.Type.Should().Be("Widget");
    }

    [Fact]
    public async Task UseBicepExtension_WithUnsupportedVersion_ReturnsUnsupportedVersionError()
    {
        var builder = CreateBuilder();
        await using var app = builder.Build();
        app.UseBicepExtension();
        await app.StartAsync();
        var client = app.GetTestClient();
        client.DefaultRequestHeaders.Add("x-ms-client-request-id", "00000000-0000-0000-0000-000000000001");
        client.DefaultRequestHeaders.Add("x-ms-correlation-request-id", "00000000-0000-0000-0000-000000000002");

        var response = await client.PostAsJsonAsync(
            "/2.0.0/resource/get",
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
    public async Task UseBicepExtension_PreservesUserServicesAndEndpoints()
    {
        var builder = CreateBuilder();
        builder.Services.AddSingleton(new GreetingService("hello"));
        await using var app = builder.Build();
        app.UseBicepExtension();
        app.MapGet("/greeting", (GreetingService greeting) => greeting.Message);
        await app.StartAsync();
        var client = app.GetTestClient();

        var response = await client.GetAsync("/greeting");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadAsStringAsync()).Should().Be("hello");
    }

    [Fact]
    public async Task MapBicepExtensionApiExplorer_InDevelopment_ServesOpenApiDocument()
    {
        var builder = CreateBuilder();
        builder.Environment.EnvironmentName = "Development";
        await using var app = builder.Build();
        app.UseBicepExtension();
        app.MapBicepExtensionApiExplorer(examples => examples.ForPreview(
            new { type = "Widget", properties = new { name = "example" } },
            new { type = "Widget", properties = new { name = "example" } }));
        await app.StartAsync();
        var client = app.GetTestClient();

        var response = await client.GetAsync("/openapi/v2.json");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var document = await response.Content.ReadAsStringAsync();
        document.Should().Contain("1.0.0");
    }

    [Fact]
    public async Task MapBicepExtensionApiExplorer_OutsideDevelopment_MapsNothing()
    {
        var builder = CreateBuilder();
        await using var app = builder.Build();
        app.UseBicepExtension();
        app.MapBicepExtensionApiExplorer();
        await app.StartAsync();
        var client = app.GetTestClient();

        var response = await client.GetAsync("/openapi/v2.json");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private static WebApplicationBuilder CreateBuilder()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddBicepExtensionServices();
        builder.Services.AddBicepExtension(
            BicepExtensionRegistrationTests.CreateAssembly("Contoso.Widget", "1.0.0"),
            extension => extension.AddHandler<GetHandler>());

        return builder;
    }

    private sealed class GreetingService
    {
        public GreetingService(string message)
        {
            this.Message = message;
        }

        public string Message { get; }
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
