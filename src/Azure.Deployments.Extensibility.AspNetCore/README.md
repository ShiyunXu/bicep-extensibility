# Azure.Deployments.Extensibility.AspNetCore

Base ASP.NET Core hosting framework for [Bicep extensions](https://github.com/Azure/bicep-extensibility). This package provides shared middleware, endpoint routing, handler registration primitives, typed handler base classes, and behavior pipeline support on top of the [Core SDK](https://github.com/Azure/bicep-extensibility/tree/main/src/Azure.Deployments.Extensibility.Core).

Public managed extensions should use `Azure.Deployments.Extensibility.Hosting.Managed`. FirstParty extensions use the internal FirstParty hosting SDK. Both hosting SDKs wrap this package.

## Base host integration

Hosting wrappers compose the shared pieces with a standard ASP.NET Core application:

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddBicepExtensionServices();

var registration = BicepExtensionRegistration.Create(builder.Services, extension => extension
    .ForResourceType("Fortune", type => type
        .AddHandler<FortunePreviewHandler>()
        .AddHandler<FortuneCreateOrUpdateHandler>()
        .AddHandler<FortuneGetHandler>()
        .AddHandler<FortuneDeleteHandler>()));

builder.Services.AddSingleton<IBicepExtensionResolver>(
    new MyExactVersionResolver("1.0.0", registration));

var app = builder.Build();

app.UseBicepExtensionMiddlewares();
app.MapBicepExtensionEndpoints();

await app.RunAsync();
```

The wrapper owns version-selection policy by implementing `IBicepExtensionResolver`. Managed uses exact ordinal version matching; FirstParty owns range parsing and multi-version selection internally.

## Key concepts

### Handler registration

Register handlers through `BicepExtensionRegistration.Create`. The framework auto-detects which handler interfaces each class implements (`IResourcePreviewHandler`, `IResourceCreateOrUpdateHandler`, `IResourceGetHandler`, `IResourceDeleteHandler`, `ILongRunningOperationGetHandler`).

```csharp
BicepExtensionRegistration.Create(services, extension => extension
    .AddHandler<FallbackHandler>()
    .ForResourceType("Employee", type => type
        .AddHandler<EmployeePreviewHandler>()
        .AddHandler<EmployeeCreateOrUpdateHandler>()));
```

### Typed handler base classes

Extend one of the typed base classes to work with strongly-typed models instead of raw `JsonObject`:

| Base class | Operation |
|-----------|-----------|
| `TypedResourcePreviewHandler<TProperties, TIdentifiers>` | Preview |
| `TypedResourceCreateOrUpdateHandler<TProperties, TIdentifiers>` | Create or update |
| `TypedResourceGetHandler<TProperties, TIdentifiers>` | Get |
| `TypedResourceDeleteHandler<TProperties, TIdentifiers>` | Delete |

Each base class automatically deserializes the request and serializes the response using the ASP.NET Core `JsonOptions`.

### Behaviors

Behaviors wrap handler invocations for cross-cutting concerns such as validation, logging, or authorization. They execute in order: **global → registration-scoped → resource-type-scoped**.

```csharp
services.AddBicepExtensionGlobalHandlerBehavior<LoggingBehavior>();

BicepExtensionRegistration.Create(services, extension => extension
    .AddHandlerBehavior<ApiVersionValidationBehavior>()
    .ForResourceType("Fortune", type => type
        .AddHandlerBehavior<FortuneAuthorizationBehavior>()
        .AddHandler<FortuneCreateOrUpdateHandler>()));
```

Implement `IResourcePreviewBehavior`, `IResourceCreateOrUpdateBehavior`, `IResourceGetBehavior`, `IResourceDeleteBehavior`, or `ILongRunningOperationGetBehavior` as needed. A single class can implement multiple behavior interfaces.

## Documentation

- [SDK overview](https://github.com/Azure/bicep-extensibility/blob/main/docs/sdks/index.md)
- [Managed SDK](https://github.com/Azure/bicep-extensibility/blob/main/docs/sdks/managed.md)
- [Bicep Extension API Contract](https://github.com/Azure/bicep-extensibility/blob/main/docs/contract/contract.md)
- [Preview Operation](https://github.com/Azure/bicep-extensibility/blob/main/docs/contract/preview-operation.md)
- [Asynchronous Operations](https://github.com/Azure/bicep-extensibility/blob/main/docs/contract/async-operations.md)

## License

This project is licensed under the [MIT License](https://github.com/Azure/bicep-extensibility/blob/main/LICENSE).
