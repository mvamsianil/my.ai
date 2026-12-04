# AIEW – Developer Environment

## 1. Purpose

This document describes the development tools and Visual Studio Code extensions recommended for the AI Engineering Workspace (AIEW).

The objective is to establish a consistent, maintainable development environment for .NET development, AI engineering, MCP server development, RAG implementations and AI agent applications.

## 2. Development Environment

| Tool | Version / Configuration | Purpose |
|---|---|---|
| Operating System | Windows 11 | Primary development environment |
| Shell | Windows PowerShell 5.1 | Workspace setup and automation |
| IDE | Visual Studio Code | Primary code editor |
| Git | 2.56.1 | Source control |
| .NET SDK | 10.0.404 | Primary .NET development SDK |
| Claude Code | 2.1.332 | AI-assisted software engineering |

## 3. Recommended VS Code Extensions

| Extension | Publisher / ID | Purpose |
|---|---|---|
| C# Dev Kit | ms-dotnettools.csdevkit | Provides project and solution management, testing and debugging support for C#/.NET development. |
| C# | ms-dotnettools.csharp | Provides C# language support, IntelliSense, syntax highlighting, debugging and code navigation. |
| .NET Runtime | ms-dotnettools.vscode-dotnet-runtime | Helps VS Code extensions acquire and manage the .NET runtime they require. |
| Docker | ms-azuretools.vscode-docker | Supports Dockerfile editing, container management and image development. |
| PowerShell | ms-vscode.powershell | Provides PowerShell IntelliSense, script debugging, syntax highlighting and terminal integration. |
| GitLens | eamodio.gitlens | Improves Git visibility with commit history, blame annotations, branch comparisons and repository insights. |
| GitHub Copilot | github.copilot | Provides AI-assisted code completion and development suggestions. |
| GitHub Copilot Chat | github.copilot-chat | Provides conversational AI assistance for code explanation, debugging and development tasks. |
| REST Client | humao.rest-client | Allows HTTP requests to be created and executed directly from `.http` files inside VS Code. |
| YAML | redhat.vscode-yaml | Provides YAML validation, IntelliSense and schema support for configuration and CI/CD files. |

## 4. Extension Management Policy

- Extensions are recommended through `.vscode/extensions.json`.
- Install extensions based on actual project requirements.
- Review extension publishers and permissions before installation.
- Avoid installing multiple extensions that provide overlapping functionality without a clear reason.
- Document newly introduced extensions and their purpose in this file.

## 5. Future Tooling

The following tools and extensions will be evaluated in subsequent AIEW phases:

- Python and Jupyter development
- Azure development tools
- Kubernetes and Helm
- Terraform and infrastructure as code
- MCP development and debugging
- AI and RAG development tooling
- Automated testing and code coverage
- Observability and application monitoring
