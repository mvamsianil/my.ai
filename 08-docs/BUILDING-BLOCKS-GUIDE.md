# AIEW BuildingBlocks Integration Guide

## 1. Overview

AIEW.BuildingBlocks provides reusable infrastructure components
for .NET applications and microservices.

Current capabilities:

- Standardized exception handling
- ProblemDetails responses
- Structured logging
- Correlation IDs
- OpenTelemetry distributed tracing
- HTTP resilience using Polly

## 2. Prerequisites

- .NET 10 SDK
- ASP.NET Core Web API
- AIEW.BuildingBlocks project or package reference
- Microsoft.Extensions.Http.Resilience NuGet package

## 3. Add the Project Reference

For a microservice inside the AIEW repository:

```powershell
dotnet add <YourApiProject.csproj> reference `
  ..\..\06-dotnet-platform\src\AIEW.BuildingBlocks\AIEW.BuildingBlocks.csproj
dotnet add package Microsoft.Extensions.Http.Resilience
