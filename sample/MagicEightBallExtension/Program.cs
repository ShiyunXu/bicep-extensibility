// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Azure.Deployments.Extensibility.AspNetCore.Behaviors;
using Azure.Deployments.Extensibility.Hosting.Managed;
using MagicEightBallExtension;
using MagicEightBallExtension.Behaviors;
using MagicEightBallExtension.Data;
using MagicEightBallExtension.Handlers;
using Microsoft.AspNetCore.Http.Json;
using V1 = MagicEightBallExtension.Handlers.V1;

var builder = WebApplication.CreateBuilder(args);

// Register application services.
builder.Services.AddSingleton<FortuneStore>();

// Demonstrate adding a custom serializer context to the JSON options.
builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, FortuneModelSerializerContext.Default);
});

// Global behaviors — run for every handler invocation.
builder.Services.AddBicepExtensionGlobalHandlerBehavior<ResponseLoggingBehavior>();
builder.Services.AddBicepExtensionGlobalHandlerBehavior<NameValidationBehavior>();
builder.Services.AddBicepExtensionGlobalHandlerBehavior(_ => new PreviewRewriteBehavior(new FakeValueSubstitutionPreviewRewriter()));

builder.AddBicepExtension(extension => extension
    // Extension-scoped behavior — validates that the resource API version is 2024-01-01 or 2024-01-01-preview.
    .AddHandlerBehavior(sp => new ApiVersionValidationBehavior("2024-01-01", "2024-01-01-preview"))
    // Generic (default) handler — not scoped to a resource type.
    .AddHandler<FortuneLongRunningOperationGetHandler>()
    // Resource-type-specific handlers for "Fortune".
    .ForResourceType("Fortune", type => type
        .AddHandler<V1.FortunePreviewHandler>()
        .AddHandler<V1.FortuneCreateOrUpdateHandler>()
        .AddHandler<V1.FortuneGetHandler>()
        .AddHandler<V1.FortuneDeleteHandler>()));

var app = builder.Build();

app.MapManagedScalarApiExplorer(FortuneExamples.Configure, "Magic Eight Ball Extension API");
app.MapBicepExtension();

await app.RunAsync();
