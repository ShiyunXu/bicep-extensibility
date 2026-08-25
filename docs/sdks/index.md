# SDK Reference

> [!WARNING]
> **This platform is a work in progress.** These packages are not yet published for extension authors, and their APIs may change without notice.

The Bicep Extensibility platform ships the following NuGet packages.

## For extension authors

| Package | Description |
|---------|-------------|
| **Azure.Deployments.Extensibility.Core** | Transport-agnostic models, handler interfaces, discriminated unions (`OneOf`), structured errors, and a fluent validation framework. Used by every extension. |
| **Azure.Deployments.Extensibility.Hosting.Managed** | Public hosting SDK for managed (third-party) and local extensions. Fixed single-version hosting on the standard ASP.NET Core `WebApplication` host. |

Both packages are covered step by step in the [learning path](../tutorials/getting-started.md).

## Internal packages

These packages are not public extension surfaces:

- **Azure.Deployments.Extensibility.AspNetCore** - the shared base hosting layer that the Managed and FirstParty SDKs build on. Extension authors do not consume it directly.
- **Azure.Deployments.Extensibility.Hosting.FirstParty** - the internal SDK for extensions that are closely integrated into the ARM deployment service (such as the MS Graph extension) and host their own extension service instead of running on the managed extension runtime. It adds multi-version and version-range support on the shared base. Documented internally; only teams adopting that hosting model should use it.

## Reference

- [Core SDK](core.md) - models, `OneOf`, validation framework
- [Managed SDK](managed.md) - hosting APIs, hosting model, error behavior
