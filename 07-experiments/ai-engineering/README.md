# AIEW Prompt Engineering

A provider-agnostic .NET library for defining, validating, rendering, registering, and reusing prompts across AI applications.

The library is part of the AIEW AI Engineering workspace:

```text
07-experiments/
└── ai-engineering/
    ├── AIEW.AIEngineering.slnx
    ├── verify.ps1
    ├── src/
    │   └── AIEW.PromptEngineering/
    └── tests/
        └── AIEW.PromptEngineering.Tests/
```

## Features

- **Prompt definitions** – group prompt metadata, messages, versions, and variables.
- **Conversation roles** – support `System`, `Developer`, `User`, and `Assistant`.
- **Variable validation** – detect invalid or duplicate variable definitions and placeholders without matching definitions.
- **Prompt rendering** – substitute runtime values into message templates.
- **Required and optional variables** – enforce required values and use defaults for optional variables.
- **Prompt registry** – register and retrieve prompts by name and version, or retrieve the latest registered version.
- **Dependency injection** – register the core services with `AddAiewPromptEngineering()`.
- **Unit tests** – test the domain models, validation, rendering, registry, and DI registration.

The library does not call an LLM. Its output is a collection of rendered `PromptMessage` objects that an application can pass to its chosen model provider.

## Requirements

- .NET 10 SDK
- PowerShell 5.1 or later for the supplied verification script

## Build and test

From the `ai-engineering` solution directory:

```powershell
.\verify.ps1
```

The script builds `AIEW.AIEngineering.slnx` and then runs the tests with `--no-build`. It stops if the build or test command fails.

You can also run the commands directly:

```powershell
dotnet build .\AIEW.AIEngineering.slnx
dotnet test .\AIEW.AIEngineering.slnx
```

## Project structure

```text
src/
└── AIEW.PromptEngineering/
    ├── Abstractions/
    │   └── IPromptRegistry.cs
    ├── DependencyInjection/
    │   └── PromptEngineeringServiceCollectionExtensions.cs
    ├── Models/
    │   ├── PromptDefinition.cs
    │   ├── PromptMessage.cs
    │   ├── PromptRole.cs
    │   └── PromptVariable.cs
    ├── Registry/
    │   └── PromptRegistry.cs
    ├── Templating/
    │   └── PromptRenderer.cs
    └── Validation/
        ├── PromptValidationResult.cs
        └── PromptValidator.cs

tests/
└── AIEW.PromptEngineering.Tests/
    ├── DependencyInjection/
    ├── Models/
    ├── Registry/
    ├── Templating/
    └── Validation/
```

## Installation / project reference

For an application in the same repository, add a project reference:

```powershell
dotnet add <path-to-your-app.csproj> reference `
  .\src\AIEW.PromptEngineering\AIEW.PromptEngineering.csproj
```

The library uses `Microsoft.Extensions.DependencyInjection.Abstractions` for its service-registration extension. The test project uses `Microsoft.Extensions.DependencyInjection` to build a service provider in DI tests.

## Register services with dependency injection

In an ASP.NET Core application:

```csharp
using AIEW.PromptEngineering.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAiewPromptEngineering();

var app = builder.Build();

app.Run();
```

The extension registers:

| Service | Lifetime |
|---|---|
| `PromptValidator` | Singleton |
| `PromptRenderer` | Singleton |
| `IPromptRegistry` / `PromptRegistry` | Singleton |

Inject the services into an application service:

```csharp
using AIEW.PromptEngineering.Abstractions;
using AIEW.PromptEngineering.Templating;

public sealed class AIService(
    IPromptRegistry promptRegistry,
    PromptRenderer promptRenderer)
{
    // Use promptRegistry and promptRenderer in application methods.
}
```

## Define a prompt

A `PromptDefinition` contains a name, description, version, messages, and optional variable definitions.

```csharp
using AIEW.PromptEngineering.Models;

var prompt = new PromptDefinition(
    name: "CodeAssistant",
    description: "Helps developers understand software concepts",
    version: "1.0.0",
    messages:
    [
        new PromptMessage(
            PromptRole.System,
            "You are a {role} specializing in {technology}."),
        new PromptMessage(
            PromptRole.User,
            "Explain {topic} with a practical example.")
    ],
    variables:
    [
        new PromptVariable("role"),
        new PromptVariable("technology"),
        new PromptVariable("topic")
    ]);
```

### Supported roles

```csharp
PromptRole.System
PromptRole.Developer
PromptRole.User
PromptRole.Assistant
```

### Define optional variables

A variable is required by default. To make it optional, set `IsRequired` to `false` and optionally supply a `DefaultValue`:

```csharp
new PromptVariable(
    Name: "language",
    IsRequired: false,
    DefaultValue: "C#")
```

If an optional variable has no supplied value and no default, the renderer substitutes an empty string.

## Validate a prompt

Use `PromptValidator` to validate the definition before registering or rendering it:

```csharp
using AIEW.PromptEngineering.Validation;

var validator = new PromptValidator();

var validation = validator.Validate(prompt);

if (!validation.IsValid)
{
    foreach (var error in validation.Errors)
    {
        Console.WriteLine(error);
    }
}
```

The current validator checks:

- Prompt name, description, and version are not blank.
- At least one message exists.
- Message content is not blank.
- Variable names follow the identifier format: letters or underscore first, followed by letters, digits, or underscores.
- Variable names are unique, ignoring case.
- Every `{placeholder}` found in message content has a matching variable definition.

## Render a prompt

Pass values in a dictionary. The renderer returns a read-only collection of messages and preserves each message's role.

```csharp
using AIEW.PromptEngineering.Templating;

var renderer = new PromptRenderer();

var values = new Dictionary<string, string?>
{
    ["role"] = "Technical Architect",
    ["technology"] = ".NET",
    ["topic"] = "Microservices"
};

var renderedMessages = renderer.Render(prompt, values);

foreach (var message in renderedMessages)
{
    Console.WriteLine($"{message.Role}: {message.Content}");
}
```

Example rendered output:

```text
System: You are a Technical Architect specializing in .NET.
User: Explain Microservices with a practical example.
```

### Rendering behaviour

- Variable lookup is case-insensitive.
- A missing required variable causes an `InvalidOperationException`.
- A missing optional variable uses its default value, or an empty string if no default is defined.
- An input key that is not defined by the prompt causes an `ArgumentException`.
- Invalid prompt definitions are rejected before rendering.
- Message roles are preserved.

## Register and retrieve prompt versions

Use `IPromptRegistry` to store prompt definitions and retrieve them by name and version.

```csharp
using AIEW.PromptEngineering.Abstractions;

public sealed class PromptCatalog(IPromptRegistry registry)
{
    public void RegisterPrompts()
    {
        registry.Register(prompt);
    }

    public PromptDefinition GetCurrentPrompt()
    {
        return registry.GetLatest("CodeAssistant");
    }

    public PromptDefinition GetSpecificVersion()
    {
        return registry.Get("CodeAssistant", "1.0.0");
    }
}
```

You can also retrieve all registered definitions:

```csharp
IReadOnlyCollection<PromptDefinition> prompts = registry.GetAll();
```

### Registry behaviour

- Prompt names are matched case-insensitively.
- Versions are parsed as `System.Version` values and ordered numerically.
- Registering an existing name/version pair throws `InvalidOperationException`; it does not overwrite the existing definition.
- Invalid version strings throw `ArgumentException`.
- Looking up a missing prompt or version throws `KeyNotFoundException`.
- The current implementation is in-memory. Registered prompts are lost when the application process stops.

Use version strings compatible with `System.Version`, for example `1.0`, `1.0.0`, or `2.1.0`. This is numeric version ordering, not full Semantic Versioning: prerelease labels such as `-beta` are not supported by `System.Version`.

## Public API summary

| Type | Responsibility |
|---|---|
| `PromptDefinition` | Prompt identity, description, version, messages, and variables |
| `PromptMessage` | A message role and its content |
| `PromptRole` | System, Developer, User, or Assistant role |
| `PromptVariable` | Variable name, required flag, and optional default |
| `PromptValidator` | Validates prompt definitions |
| `PromptValidationResult` | Validation status and errors |
| `PromptRenderer` | Resolves variables and produces rendered messages |
| `IPromptRegistry` | Contract for registering and retrieving prompts |
| `PromptRegistry` | Thread-safe in-memory registry |
| `AddAiewPromptEngineering()` | Registers services with .NET DI |

## Current limitations and next steps

This is the initial implementation. The following capabilities are not yet included:

- Persistent prompt storage (JSON, database, or remote store).
- LLM provider adapters or model invocation.
- Prompt evaluation and scoring.
- Prompt change history, approval workflows, or deployment controls.
- Token counting and context-window management.
- A prompt catalog of production-ready software engineering prompts.

The registry currently stores definitions in memory. Also, callers should validate definitions before registration; the registry currently validates the version format and duplicate name/version only, not the full prompt definition.

## Contributing / development workflow

1. Make changes in `src/AIEW.PromptEngineering`.
2. Add or update tests in `tests/AIEW.PromptEngineering.Tests`.
3. Run `.\verify.ps1` from the solution directory.
4. Commit only after the build and tests pass.
