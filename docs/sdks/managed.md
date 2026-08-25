# Managed Hosting SDK

**Package:** `Azure.Deployments.Extensibility.Hosting.Managed`

The Managed Hosting SDK is the public hosting SDK for third-party and local Bicep extensions. Use it when you are building an extension service that should be hosted as one managed extension version.

> [!IMPORTANT]
> The Managed Hosting SDK and managed extension platform are still a work in progress. They are not ready for public extension authors to consume yet. The APIs and hosting requirements documented here may change before release.

## When to use it

Use this SDK if you are a public or third-party extension developer. It gives you the standard host shape expected by managed extensions:

- one exact extension version per process
- extension identity read from MSBuild-emitted assembly metadata
- shared Bicep extension middleware and contract endpoints
- Scalar API explorer support in development
- a fixed `GET /ping` health endpoint

Do not use the lower-level ASP.NET Core hosting layer directly for extension authoring. It is shared infrastructure for hosting SDKs. Microsoft internal teams can also choose the managed route when the managed extension runtime fits their hosting model. Teams with ARM-integrated, self-hosted services should use the internal FirstParty Hosting SDK documentation when it is available.

## What you implement

You provide:

- resource property and identifier models
- operation handlers for preview, create/update, get, delete, and optionally long-running-operation polling
- optional behaviors for validation, logging, authorization, preview rewriting, or other cross-cutting logic
- optional model validators

The Managed Hosting SDK provides the web host integration around those pieces.

## Project metadata

Set the extension identity in your extension project's `.csproj`:

```xml
<PropertyGroup>
  <BicepExtensionName>Contoso.Widgets</BicepExtensionName>
  <BicepExtensionVersion>1.0.0</BicepExtensionVersion>
</PropertyGroup>
```

The package emits these values as assembly metadata. Startup fails if either value is missing.

## Host setup

```csharp
using Azure.Deployments.Extensibility.Hosting.Managed;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<WidgetStore>();

builder.AddBicepExtension(extension => extension
    .ForResourceType("Widget", resource => resource
        .AddHandler<WidgetPreviewHandler>()
        .AddHandler<WidgetCreateOrUpdateHandler>()
        .AddHandler<WidgetGetHandler>()
        .AddHandler<WidgetDeleteHandler>()));

var app = builder.Build();

app.MapBicepExtension();

await app.RunAsync();
```

`AddBicepExtension` registers shared serialization, exception handling, handler runtime, health checks, and an exact-version resolver. `MapBicepExtension` adds shared middleware, maps the Bicep extension contract endpoints at the root path, and maps `GET /ping`.

## What the SDK configures

| API | What it does |
|-----|--------------|
| `AddBicepExtension(...)` | Registers the managed extension identity, shared runtime services, health checks, exact-version resolver, handlers, and registration-scoped behaviors. |
| `AddBicepExtensionGlobalHandlerBehavior<T>()` | Registers a behavior that wraps every handler invocation, including unsupported-version responses. |
| `MapBicepExtension()` | Adds shared request middleware, maps all extension contract endpoints, and maps `GET /ping`. |
| `MapManagedScalarApiExplorer(...)` | Maps the Scalar UI and OpenAPI document in development and injects the managed extension version. |

## Version routing

Managed extensions serve exactly one version per process. The incoming `{extensionVersion}` route value is compared ordinally with `BicepExtensionVersion`; it is not parsed as a semantic version range.

To serve multiple versions, run one managed extension process per version. Version-range selection is handled by the internal FirstParty Hosting SDK for teams that choose the ARM-integrated, self-hosted model.

## Handlers and behaviors

The Managed Hosting SDK uses a fluent builder for handler and behavior registration:

| Method | Description |
|--------|-------------|
| `ForResourceType(name, configure)` | Scopes handlers and behaviors to a resource type. |
| `AddHandler<T>()` | Registers a handler. The operation is inferred from the handler interface. |
| `AddHandlerBehavior<T>()` | Registers a behavior for this extension registration or resource type. |

Global behaviors can be registered on `IServiceCollection` with `AddBicepExtensionGlobalHandlerBehavior<T>()` before building the app.

## Health endpoint

`MapBicepExtension()` maps `GET /ping` and evaluates registered ASP.NET Core health checks. It returns `200 OK` unless the health report is unhealthy, in which case it returns `503 Service Unavailable`.

## Scalar API explorer

Managed extensions can expose the Scalar API explorer in development:

```csharp
var app = builder.Build();

app.MapManagedScalarApiExplorer(examples => examples
    .ForGet(
        request: new { type = "Widget", identifiers = new { name = "example" } },
        response: new { type = "Widget", identifiers = new { name = "example" }, properties = new { name = "example" } }));

app.MapBicepExtension();
await app.RunAsync();
```

The explorer serves the embedded OpenAPI contract and automatically uses the managed extension version from `BicepExtensionVersion`.
