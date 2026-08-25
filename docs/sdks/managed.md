# Managed SDK

**Package:** `Azure.Deployments.Extensibility.Hosting.Managed`

> [!WARNING]
> **This SDK is a work in progress and is not yet ready for extension authors.** It is not published, and its APIs may change without notice.

The Managed SDK is the public hosting SDK for **managed (third-party) and local** Bicep extensions. It hosts your extension on the standard ASP.NET Core `WebApplication` host with a fixed single-version hosting model: it installs the shared middleware, maps the extension contract routes, and adds a fixed `GET /ping` health endpoint - while leaving you in full control of the rest of the application.

New here? Start with the [learning path](../tutorials/getting-started.md) instead of this reference.

## Hosting model

A managed extension process:

- Serves **exactly one extension version**. Version ranges are not supported. The version from the request route (`/{extensionVersion}/resource/...`) is compared ordinally against the hosted version and is never parsed as a semantic version or range.
- Reads its **extension identity** (name and version) from assembly metadata emitted by the NuGet package from your project's MSBuild properties.
- Installs shared **exception handling, request culture, and request correlation** middleware.
- Maps the contract routes at the application root plus `GET /ping`.

## Extension identity

In the extension project file (`.csproj`):

```xml
<PropertyGroup>
  <ExtensionName>MyCompany.MyExtension</ExtensionName>
  <ExtensionVersion>1.0.0</ExtensionVersion>
</PropertyGroup>
```

The package emits these values as the `BicepExtension.Name` and `BicepExtension.Version` assembly metadata attributes at build time. If either property is missing, `AddBicepExtension` fails at startup with an error that names the missing property.

## Registering and mapping the extension

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddBicepExtensionServices();
builder.Services.AddBicepExtension(extension => extension
    .AddHandler<MyLongRunningOperationGetHandler>()
    .ForResourceType("MyResource", type => type
        .AddHandler<MyPreviewHandler>()
        .AddHandler<MyCreateOrUpdateHandler>()
        .AddHandler<MyGetHandler>()
        .AddHandler<MyDeleteHandler>()));

var app = builder.Build();

app.UseBicepExtension();

await app.RunAsync();
```

### Key APIs

| API | Description |
|-----|-------------|
| `AddBicepExtensionServices()` | Registers the shared runtime: JSON options, contract-shaped problem details, the default exception handler, the handler runtime, health services, and `IHttpContextAccessor`. |
| `AddBicepExtension(configure)` | Creates one immutable handler/behavior registration and an exact-version resolver. Call **exactly once**. |
| `UseBicepExtension()` | Installs the shared middleware and maps the contract routes and `GET /ping`. Call **exactly once** on the built `WebApplication`. |
| `AddBicepExtensionGlobalHandlerBehavior<T>()` | Registers a behavior that wraps every handler invocation, including unsupported versions. |
| `MapBicepExtensionApiExplorer(...)` | Maps the development-time [Scalar](https://scalar.com/) API explorer. The version dropdown defaults to your hosted version. Only mapped in the Development environment. |

`AddBicepExtension` configures handlers and behaviors through `IBicepExtensionBuilder`:

- `AddHandler<THandler>()` - registers a generic (default) handler. The SDK detects the operation from the handler interfaces the class implements.
- `ForResourceType(name, configure)` - scopes handlers and behaviors to a resource type.
- `AddHandlerBehavior<TBehavior>()` - registers a behavior for this extension's handlers.

Because a managed process hosts one version, there are no version-scoped registrations and no version ranges - the single registration serves every matching request.

For strongly-typed models, see the [Typed Handlers tutorial](../tutorials/typed-handlers.md). For cross-cutting logic, see the [Behaviors tutorial](../tutorials/behaviors.md).

## Error behavior

Requests for any extension version other than the hosted one fail with an `UnsupportedExtensionVersion` error; malformed version strings are never parsed and are rejected the same way. Missing identity metadata, duplicate `AddBicepExtension` calls, or duplicate `UseBicepExtension` calls throw an `InvalidOperationException` with a message describing the fix.

## Composition

The Managed SDK composes with the standard host. Arbitrary user services, middleware, and endpoints remain available:

```csharp
builder.Services.AddSingleton<IMyBackend, MyBackend>();

var app = builder.Build();

app.UseBicepExtension();
app.MapGet("/status", (IMyBackend backend) => backend.Status);

await app.RunAsync();
```

## Next steps

- [Core SDK](core.md) - models, `OneOf`, validation framework.
- [Learning path](../tutorials/getting-started.md) - build your first extension step by step.
- [Sample extension](https://github.com/Azure/bicep-extensibility/tree/main/sample/MagicEightBallExtension) - a complete working extension.
