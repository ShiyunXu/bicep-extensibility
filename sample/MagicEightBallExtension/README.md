# Magic 8-Ball Extension — Sample Bicep Extension

A fun sample extension that demonstrates how to build a Bicep extension using the **Managed SDK** (`Azure.Deployments.Extensibility.Hosting.Managed`). It implements a **Magic 8-Ball** resource provider: you ask a question, shake the 8-ball, and get a fortune!

A managed extension process hosts **exactly one extension version**. This sample hosts version `2.0.0` of the `Contoso.MagicEightBall` extension, declared in the project file:

```xml
<PropertyGroup>
  <ExtensionName>Contoso.MagicEightBall</ExtensionName>
  <ExtensionVersion>2.0.0</ExtensionVersion>
</PropertyGroup>
```

This sample exercises **all 5 API endpoints** defined by the extension contract:

| Endpoint | What it does in this sample |
|---|---|
| **Preview** | Returns a preview fortune without persisting anything. Demonstrates handling of `unevaluated` expressions and preview metadata (`readOnly`, `calculated`), with placeholder `confidence` and `mood` values. |
| **Create or Update** | Shakes the 8-ball, generates a random fortune, and stores it. One special fortune ("The cosmos need more time to decide...") triggers a **long-running operation** (202 Accepted). |
| **Get** | Retrieves a stored fortune by name. Returns 404 if it doesn't exist. |
| **Delete** | Removes a fortune. Returns 204 if it was already gone. |
| **Get LRO** | Polls the status of a "cosmic contemplation" operation. Completes after 5 seconds. |

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Build & Run

```bash
cd sample/MagicEightBallExtension
dotnet run
```

The server starts at `http://localhost:5000` by default. When running in the Development environment, open the **Scalar API explorer** at:

```
http://localhost:5000/scalar
```

The explorer serves the OpenAPI contract pre-filled with examples for the hosted version. A fixed `GET /ping` health endpoint is also mapped by the SDK.

## Try It Out

All endpoints require `x-ms-client-request-id` and `x-ms-correlation-request-id` headers, plus `Referer`, `traceparent`, and `tracestate`. The extension version segment must match the hosted version exactly (`2.0.0`) — any other version fails with an `UnsupportedExtensionVersion` error.

### 1. Preview a Fortune

```bash
curl -X POST http://localhost:5000/2.0.0/resource/preview \
  -H "Content-Type: application/json" \
  -H "x-ms-client-request-id: test-001" \
  -H "x-ms-correlation-request-id: corr-001" \
  -H "Referer: http://localhost" \
  -H "traceparent: 00-0af7651916cd43dd8448eb211c80319c-b7ad6b7169203331-01" \
  -H "tracestate: congo=t61rcWkgMzE" \
  -d '{
    "type": "Fortune",
    "apiVersion": "2025-01-01",
    "properties": {
      "name": "my-fortune",
      "question": "Will this sample work?"
    }
  }'
```

**Expected response (200 OK):**
```json
{
  "type": "Fortune",
  "apiVersion": "2025-01-01",
  "identifiers": { "name": "my-fortune" },
  "properties": {
    "name": "my-fortune",
    "question": "Will this sample work?",
    "fortune": "Preview: The stars are aligning... (actual fortune generated on create)",
    "answeredAt": "2025-10-01T12:00:00.0000000+00:00",
    "confidence": 42,
    "mood": "Cosmic"
  },
  "metadata": {
    "calculated": ["/properties/fortune", "/properties/answeredAt", "/properties/confidence", "/properties/mood"],
    "readOnly": ["/properties/fortune", "/properties/confidence", "/properties/mood"]
  }
}
```

### 2. Create a Fortune

```bash
curl -X POST http://localhost:5000/2.0.0/resource/createOrUpdate \
  -H "Content-Type: application/json" \
  -H "x-ms-client-request-id: test-002" \
  -H "x-ms-correlation-request-id: corr-002" \
  -H "Referer: http://localhost" \
  -H "traceparent: 00-0af7651916cd43dd8448eb211c80319c-b7ad6b7169203331-01" \
  -H "tracestate: congo=t61rcWkgMzE" \
  -d '{
    "type": "Fortune",
    "apiVersion": "2025-01-01",
    "properties": {
      "name": "my-fortune",
      "question": "Should I use Bicep?"
    }
  }'
```

**Expected response — synchronous (200 OK):**
```json
{
  "type": "Fortune",
  "apiVersion": "2025-01-01",
  "identifiers": { "name": "my-fortune" },
  "properties": {
    "name": "my-fortune",
    "question": "Should I use Bicep?",
    "fortune": "It is certain.",
    "answeredAt": "2025-10-01T12:00:00.0000000+00:00",
    "confidence": 85,
    "mood": "Cosmic"
  }
}
```

**Or — long-running (202 Accepted):** if the cosmos need more time:
```json
{
  "status": "CosmicContemplation",
  "retryAfterSeconds": 3,
  "operationHandle": { "operationId": "abc123..." }
}
```

### 3. Poll a Long-Running Operation

If you got a 202, poll the LRO endpoint:

```bash
curl -X POST http://localhost:5000/2.0.0/longRunningOperation/get \
  -H "Content-Type: application/json" \
  -H "x-ms-client-request-id: test-003" \
  -H "x-ms-correlation-request-id: corr-003" \
  -H "Referer: http://localhost" \
  -H "traceparent: 00-0af7651916cd43dd8448eb211c80319c-b7ad6b7169203331-01" \
  -H "tracestate: congo=t61rcWkgMzE" \
  -d '{ "operationId": "abc123..." }'
```

**While contemplating:**
```json
{
  "status": "CosmicContemplation",
  "retryAfterSeconds": 3,
  "operationHandle": { "operationId": "abc123..." }
}
```

**After 5 seconds:**
```json
{
  "status": "Succeeded"
}
```

### 4. Get a Fortune

```bash
curl -X POST http://localhost:5000/2.0.0/resource/get \
  -H "Content-Type: application/json" \
  -H "x-ms-client-request-id: test-004" \
  -H "x-ms-correlation-request-id: corr-004" \
  -H "Referer: http://localhost" \
  -H "traceparent: 00-0af7651916cd43dd8448eb211c80319c-b7ad6b7169203331-01" \
  -H "tracestate: congo=t61rcWkgMzE" \
  -d '{
    "type": "Fortune",
    "apiVersion": "2025-01-01",
    "identifiers": { "name": "my-fortune" }
  }'
```

**If found (200 OK):** returns the resource. **If not found (404).**

### 5. Delete a Fortune

```bash
curl -X POST http://localhost:5000/2.0.0/resource/delete \
  -H "Content-Type: application/json" \
  -H "x-ms-client-request-id: test-005" \
  -H "x-ms-correlation-request-id: corr-005" \
  -H "Referer: http://localhost" \
  -H "traceparent: 00-0af7651916cd43dd8448eb211c80319c-b7ad6b7169203331-01" \
  -H "tracestate: congo=t61rcWkgMzE" \
  -d '{
    "type": "Fortune",
    "apiVersion": "2025-01-01",
    "identifiers": { "name": "my-fortune" }
  }'
```

**If deleted (200 OK):** returns the deleted resource. **If already gone (204 No Content).**

## How It Works

The extension is wired up in `Program.cs` using the standard `WebApplication` host and the Managed SDK:

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<FortuneStore>();
builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, FortuneModelSerializerContext.Default);
});

builder.Services.AddBicepExtensionServices();

// Global behaviors — run for every handler invocation.
builder.Services.AddBicepExtensionGlobalHandlerBehavior<ResponseLoggingBehavior>();
builder.Services.AddBicepExtensionGlobalHandlerBehavior<NameValidationBehavior>();
builder.Services.AddBicepExtensionGlobalHandlerBehavior(_ =>
    new PreviewRewriteBehavior(new FakeValueSubstitutionPreviewRewriter()));

// The hosted version comes from the ExtensionVersion MSBuild property (2.0.0).
builder.Services.AddBicepExtension(extension => extension
    .AddHandlerBehavior(sp => new ApiVersionValidationBehavior("2025-01-01", "2025-01-01-preview"))
    .AddHandler<FortuneLongRunningOperationGetHandler>()
    .ForResourceType("Fortune", type => type
        .AddHandler<FortunePreviewHandler>()
        .AddHandler<FortuneCreateOrUpdateHandler>()
        .AddHandler<FortuneGetHandler>()
        .AddHandler<FortuneDeleteHandler>()));

var app = builder.Build();

app.UseBicepExtension();

app.MapBicepExtensionApiExplorer(
    configureExamples: FortuneExamples.Configure,
    title: "Magic Eight Ball Extension API");

await app.RunAsync();
```

Each handler extends one of the SDK's typed base classes (`TypedResourceCreateOrUpdateHandler<TProperties, TIdentifiers>`, `TypedResourceGetHandler<TProperties, TIdentifiers>`, etc.) and overrides a single `HandleAsync` method. The SDK handles:
- JSON serialization/deserialization (with support for custom `JsonSerializerContext` via `JsonOptions`)
- Request header extraction and correlation
- Error handling and `ErrorResponse` mapping
- Exact-version routing — the hosted version (`2.0.0`) is read from assembly metadata emitted from the `ExtensionName`/`ExtensionVersion` project properties
- **Behaviors** (decorators) that run cross-cutting logic before/after handlers — both global (e.g., `ResponseLoggingBehavior`) and extension-scoped (e.g., `ApiVersionValidationBehavior`)
- Resource-type routing via `ForResourceType` — handlers are scoped to specific resource types like `"Fortune"`

## Project Structure

```
sample/MagicEightBallExtension/
├── Program.cs                                     # Entry point — wires up services, handlers, and behaviors
├── FortuneExamples.cs                             # OpenAPI examples for the Scalar explorer
├── MagicEightBallExtension.csproj                 # Project file — declares ExtensionName/ExtensionVersion
├── README.md                                      # This file
├── Behaviors/
│   ├── ApiVersionValidationBehavior.cs            # Extension-scoped: validates resource API version
│   ├── NameValidationBehavior.cs                  # Global: validates required "name" property/identifier
│   └── ResponseLoggingBehavior.cs                 # Global: logs handler results
├── Data/
│   └── FortuneStore.cs                            # Thread-safe in-memory store for resources and LROs
├── Handlers/
│   ├── FortuneLongRunningOperationGetHandler.cs   # LRO polling
│   ├── FortunePreviewHandler.cs                   # Preview — confidence & mood placeholders
│   ├── FortuneCreateOrUpdateHandler.cs            # Create/Update — adds confidence & mood
│   ├── FortuneGetHandler.cs                       # Get
│   └── FortuneDeleteHandler.cs                    # Delete
└── Models/
    ├── FortuneModels.cs                           # FortuneProperties, FortuneIdentifiers
    └── FortuneModelSerializerContext.cs           # Source-generated JSON serializer context
```
