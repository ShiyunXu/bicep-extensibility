# Bicep Extensibility

[![codecov](https://codecov.io/gh/Azure/bicep-extensibility/branch/main/graph/badge.svg)](https://codecov.io/gh/Azure/bicep-extensibility)

Build **Bicep extensions**: API services that let users deploy Azure data-plane or non-Azure resources through Bicep files and ARM templates.

> [!WARNING]
> **This platform is a work in progress.** The SDKs and the API contract are under active development and are not yet ready for extension authors. Packages may not be published, and APIs may change without notice. Watch this repository for announcements.

## Build an extension

Start with the learning path. It takes you from the protocol to a running extension:

1. [How extensions work](contract/index.md)
2. [Getting started](tutorials/getting-started.md)
3. [Typed handlers](tutorials/typed-handlers.md)
4. [Behaviors](tutorials/behaviors.md)
5. [Validators](tutorials/validators.md)

Along the way you will use two NuGet packages: **Azure.Deployments.Extensibility.Core** for the contract models and handler interfaces, and **Azure.Deployments.Extensibility.Hosting.Managed** to host the extension on ASP.NET Core.

## Self-hosted extensions (advanced)

Most teams should take the managed route above. Extensions that are closely integrated into the ARM deployment service, such as the MS Graph extension, do not run on the managed extension runtime. Their teams host the extension service themselves using the internal **Azure.Deployments.Extensibility.Hosting.FirstParty** SDK, which adds multi-version and version-range support on top of the shared hosting layer. This route is documented internally and is intended only for teams that need that model. Microsoft internal teams can also choose the managed route; contact the Azure Deployments team for guidance.

## Reference

- [API Contract](contract/contract.md): the full protocol specification
- [Async Operations](contract/async-operations.md): long-running operation patterns
- [Preview Operation](contract/preview-operation.md): unevaluated expressions and What-If
- [Core SDK](sdks/core.md): models, `OneOf`, validation
- [Managed SDK](sdks/managed.md): hosting APIs and hosting model
- <xref:Azure.Deployments.Extensibility.Core.V2.Contracts.Models>: Core API reference
- <xref:Azure.Deployments.Extensibility.Hosting.Managed>: Managed API reference
- [Sample extension](https://github.com/Azure/bicep-extensibility/tree/main/sample/MagicEightBallExtension): a complete working extension
