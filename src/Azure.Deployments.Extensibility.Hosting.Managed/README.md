# Azure.Deployments.Extensibility.Hosting.Managed

Managed hosting SDK for public Bicep extensions. This package wraps `Azure.Deployments.Extensibility.AspNetCore` with exact-version routing, shared middleware, contract endpoint mapping, and a `GET /ping` health endpoint.

Set `BicepExtensionName` and `BicepExtensionVersion` in your extension project. The package emits them as assembly metadata and reads them at startup.

```xml
<PropertyGroup>
  <BicepExtensionName>Contoso.Widgets</BicepExtensionName>
  <BicepExtensionVersion>1.0.0</BicepExtensionVersion>
</PropertyGroup>
```

```csharp
using Azure.Deployments.Extensibility.Hosting.Managed;

var builder = WebApplication.CreateBuilder(args);

builder.AddBicepExtension(extension => extension
    .ForResourceType("Widget", resource => resource
        .AddHandler<WidgetGetHandler>()));

var app = builder.Build();
app.MapManagedScalarApiExplorer();
app.MapBicepExtension();
await app.RunAsync();
```
