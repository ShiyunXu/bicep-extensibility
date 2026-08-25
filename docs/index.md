# Bicep Extensibility

[![codecov](https://codecov.io/gh/Azure/bicep-extensibility/branch/main/graph/badge.svg)](https://codecov.io/gh/Azure/bicep-extensibility)

Bicep Extensibility lets you build **Bicep extensions**. An extension is an HTTP service that lets Bicep and ARM deployments manage Azure data-plane resources or non-Azure resources.

> [!IMPORTANT]
> The Bicep Extensibility platform and SDKs are a work in progress. They are not ready for public extension authors to consume yet. APIs, packages, hosting requirements, and onboarding guidance may change before the platform is ready for broader use.

## Where to start

### Public and third-party extension developers

Start with [Getting Started](tutorials/getting-started.md), then read the [Managed Hosting SDK](sdks/managed.md). After that, continue with [Typed Handlers](tutorials/typed-handlers.md), [Behaviors](tutorials/behaviors.md), and [Validators](tutorials/validators.md).

### Microsoft first-party teams

Microsoft internal teams can choose between two hosting models. Use the Managed Hosting SDK if you want the managed extension runtime. Use the internal FirstParty Hosting SDK only if your extension is closely integrated with the ARM deployment service, such as the MS Graph extension, and your team will host and operate the extension service directly. The public [Core SDK](sdks/core.md) and [HTTP contract](contract/contract.md) docs are useful references, but they do not describe first-party hosting, authentication, or version-range policy.

### Protocol implementers

Start with the [Extension API Contract](contract/contract.md). For operation-specific details, read [Async Operations](contract/async-operations.md) and [Preview Operation](contract/preview-operation.md).

### SDK maintainers

Use the repository source and design notes. The lower-level ASP.NET Core hosting layer is shared infrastructure for hosting SDKs, not a public extension-authoring surface.

## How it works

A Bicep extension implements resource operations such as preview, create/update, get, delete, and long-running-operation polling. The Bicep Extensibility Host, a component of `Microsoft.Resources/deployments`, calls your extension over the [Extension API Contract](contract/contract.md) during deployment.

For public extensions, use the Managed Hosting SDK. It wires the standard ASP.NET Core host, maps the extension contract endpoints, configures shared middleware, and serves one exact extension version per process.

## Public SDKs

| Package | Use it for |
|---------|------------|
| **Azure.Deployments.Extensibility.Core** | Contract models, handler interfaces, discriminated unions, structured errors, and validation. |
| **Azure.Deployments.Extensibility.Hosting.Managed** | Hosting public managed extensions with exact-version routing, identity metadata, root contract endpoints, Scalar API explorer support, and `GET /ping`. |

## Internal SDKs

| Package | Use it for |
|---------|------------|
| **Azure.Deployments.Extensibility.Hosting.FirstParty** | Internal first-party extensions that are closely integrated with the ARM deployment service and are hosted by the extension team. Documentation link will be added later. |

## Common links

- [Getting Started](tutorials/getting-started.md)
- [Managed Hosting SDK](sdks/managed.md)
- [Core SDK](sdks/core.md)
- [Extension API Contract](contract/contract.md)
- [Magic 8-Ball sample](https://github.com/Azure/bicep-extensibility/tree/main/sample/MagicEightBallExtension)
- <xref:Azure.Deployments.Extensibility.Core.V2.Contracts.Models>: Core API Reference
- <xref:Azure.Deployments.Extensibility.Hosting.Managed>: Managed API Reference
