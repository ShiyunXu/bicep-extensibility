# SDKs

Bicep Extensibility SDKs are split by role. Most extension authors need only the **Managed Hosting SDK** and the **Core SDK**.

> [!IMPORTANT]
> The SDKs are still under active development and are not ready for extension authors to consume yet. Use these docs to understand the planned authoring model, but expect APIs, package names, and hosting requirements to change.

## Which SDK should I use?

| Audience | SDK | Notes |
|----------|-----|-------|
| Public or third-party extension authors | [Azure.Deployments.Extensibility.Hosting.Managed](managed.md) | Start here for hosting. It depends on the shared Core and ASP.NET Core infrastructure. |
| All handler/model authors | [Azure.Deployments.Extensibility.Core](core.md) | Defines request/response models, handler interfaces, errors, `OneOf`, and validators. |
| Microsoft first-party extension teams using the managed runtime | [Azure.Deployments.Extensibility.Hosting.Managed](managed.md) | MSFT internal teams can choose this route when the managed extension runtime fits their hosting model. |
| Microsoft first-party extension teams with ARM-integrated self-hosted services | `Azure.Deployments.Extensibility.Hosting.FirstParty` | Internal package in the Blueprint repository for extensions such as MS Graph that are closely integrated with ARM deployments and do not use the managed extension runtime. Internal docs will be linked later. |
| Hosting SDK maintainers | ASP.NET Core base hosting layer | Implementation detail for `Hosting.Managed` and `Hosting.FirstParty`; not documented as an extension-authoring SDK. |

## Recommended reading order

For public extension developers:

1. [Getting Started](../tutorials/getting-started.md)
2. [Managed Hosting SDK](managed.md)
3. [Typed Handlers](../tutorials/typed-handlers.md)
4. [Behaviors](../tutorials/behaviors.md)
5. [Validators](../tutorials/validators.md)
6. [Extension API Contract](../contract/contract.md), when you need protocol details

For first-party teams, choose the hosting model first. If your team wants the managed extension runtime, use the Managed Hosting SDK. If your extension is tightly integrated with the ARM deployment service and your team hosts the service directly, use the internal FirstParty Hosting SDK docs when they are available. The public Core and contract docs are still useful references, but they do not describe first-party hosting, authentication, or version-range policy.

## Packages

| Package | Description |
|---------|-------------|
| **Azure.Deployments.Extensibility.Core** | Transport-agnostic models, handler interfaces, discriminated unions (`OneOf`), structured errors, and a fluent validation framework. |
| **Azure.Deployments.Extensibility.Hosting.Managed** | Public managed hosting SDK with exact-version routing, extension identity metadata, root contract endpoints, Scalar API explorer support, and `GET /ping`. |
| **Azure.Deployments.Extensibility.Hosting.FirstParty** | Internal first-party hosting SDK for ARM-integrated, self-hosted extension services that do not use the managed extension runtime. Documentation will be added internally later. |
