# Azure.Deployments.Extensibility.Hosting.Managed

> **This SDK is a work in progress and is not yet ready for extension authors.** It is not published, and its APIs may change without notice.

ASP.NET Core hosting SDK for **managed (third-party)** [Bicep extensions](https://github.com/Azure/bicep-extensibility). It wraps the [AspNetCore base SDK](https://github.com/Azure/bicep-extensibility/tree/main/src/Azure.Deployments.Extensibility.AspNetCore) with a fixed, single-version hosting model on the standard `WebApplication` host.

A managed extension process:

- Serves **exactly one extension version**. Version ranges are not supported; the incoming route version is compared ordinally against the hosted version and is never parsed.
- Reads its **extension identity** (`ExtensionName` and `ExtensionVersion`) from assembly metadata emitted by this package from the extension project's MSBuild properties.
- Installs the shared exception-handling, request culture, and request correlation middleware.
- Maps the **bare** Bicep extension contract routes and a fixed `GET /ping` health endpoint.

## Quick start

Set the extension identity in the extension project file:

```xml
<PropertyGroup>
  <ExtensionName>MyCompany.MyExtension</ExtensionName>
  <ExtensionVersion>1.0.0</ExtensionVersion>
</PropertyGroup>
```

Then compose the host with the standard ASP.NET Core builder:

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddBicepExtensionServices();
builder.Services.AddBicepExtension(extension => extension
    .AddHandler<FortuneLongRunningOperationGetHandler>()
    .ForResourceType("Fortune", type => type
        .AddHandler<FortunePreviewHandler>()
        .AddHandler<FortuneCreateOrUpdateHandler>()
        .AddHandler<FortuneGetHandler>()
        .AddHandler<FortuneDeleteHandler>()));

var app = builder.Build();

app.UseBicepExtension(); // shared middleware, bare contract routes, GET /ping

await app.RunAsync();
```

## Notes

- `AddBicepExtension` must be called exactly once; a managed process hosts one version.
- `UseBicepExtension` must be called exactly once on the built `WebApplication`.
- Arbitrary user services, middleware, and endpoints can be added alongside the extension.
- Requests for any other extension version are rejected by the runtime as unsupported.
