// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Deployments.Extensibility.AspNetCore.Behaviors;
using Azure.Deployments.Extensibility.AspNetCore.Extensions;
using MagicEightBallExtension;
using MagicEightBallExtension.Behaviors;
using MagicEightBallExtension.Data;
using MagicEightBallExtension.Handlers;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Register application services.
builder.Services.AddSingleton<FortuneStore>();

// Demonstrate adding a custom serializer context to the JSON options.
builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, FortuneModelSerializerContext.Default);
});

builder.Services.AddBicepExtensionServices();

// Global behaviors — run for every handler invocation.
builder.Services.AddBicepExtensionGlobalHandlerBehavior<ResponseLoggingBehavior>();
builder.Services.AddBicepExtensionGlobalHandlerBehavior<NameValidationBehavior>();
builder.Services.AddBicepExtensionGlobalHandlerBehavior(_ => new PreviewRewriteBehavior(new FakeValueSubstitutionPreviewRewriter()));

// Register the extension. A managed extension process hosts exactly one version, which is read
// from the ExtensionName/ExtensionVersion MSBuild properties in the project file.
builder.Services.AddBicepExtension(extension => extension
    // Extension-scoped behavior — validates that the resource API version is 2025-01-01 or 2025-01-01-preview.
    .AddHandlerBehavior(sp => new ApiVersionValidationBehavior("2025-01-01", "2025-01-01-preview"))
    // Generic (default) handler — not scoped to a resource type.
    .AddHandler<FortuneLongRunningOperationGetHandler>()
    // Resource-type-specific handlers for "Fortune".
    .ForResourceType("Fortune", type => type
        .AddHandler<FortunePreviewHandler>()
        .AddHandler<FortuneCreateOrUpdateHandler>()
        .AddHandler<FortuneGetHandler>()
        .AddHandler<FortuneDeleteHandler>()));

var app = builder.Build();

// Installs the shared middleware, maps the bare contract routes, and adds GET /ping.
app.UseBicepExtension();

// Development-time Scalar API explorer, pre-filled with examples for the hosted version.
app.MapBicepExtensionApiExplorer(
    configureExamples: FortuneExamples.Configure,
    title: "Magic Eight Ball Extension API");

await app.RunAsync();
