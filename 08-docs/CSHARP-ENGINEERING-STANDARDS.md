# AIEW – C# Engineering Standards

## 1. Purpose

This document defines coding standards and architectural principles for all C# and .NET projects developed within the AI Engineering Workspace (AIEW).

The objective is to build software that is maintainable, testable, secure, scalable and observable.

## 2. Technology Standards

| Area | Standard |
|---|---|
| Primary Framework | .NET 10 |
| Language | C# |
| API Development | ASP.NET Core Web API |
| ORM | Entity Framework Core |
| SQL Access | Dapper when appropriate |
| Logging | Microsoft.Extensions.Logging |
| Dependency Injection | Microsoft.Extensions.DependencyInjection |
| Unit Testing | xUnit |
| Mocking | NSubstitute or Moq |
| API Documentation | OpenAPI |
| Source Control | Git |

## 3. Coding Conventions

### 3.1 Naming

- Classes, methods and properties: PascalCase.
- Interfaces: Prefix with `I`.
- Private fields: `_camelCase`.
- Local variables and parameters: camelCase.
- Constants: PascalCase.
- Use meaningful names. Avoid unexplained abbreviations.

Example:

```csharp
public class OrderService
{
    private readonly ILogger<OrderService> _logger;

    public OrderService(ILogger<OrderService> logger)
    {
        _logger = logger;
    }

    public async Task ProcessOrderAsync(
        int orderId,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Processing order {OrderId}", orderId);

        await Task.CompletedTask;
    }
}
```

### 3.2 General coding practices

- Prefer explicit and readable code.
- Follow the Single Responsibility Principle.
- Avoid unnecessary code duplication.
- Use guard clauses for input validation.
- Prefer immutable data where practical.
- Enable nullable reference types.
- Avoid magic strings and magic numbers.
- Keep methods focused and reasonably small.

## 4. SOLID Principles

All application designs should consider the five SOLID principles.

| Principle | Description |
|---|---|
| Single Responsibility | A class should have one clear responsibility. |
| Open/Closed | Components should be open for extension but closed for modification. |
| Liskov Substitution | Implementations must be substitutable for their abstractions. |
| Interface Segregation | Prefer focused interfaces over large interfaces. |
| Dependency Inversion | High-level components should depend on abstractions. |

## 5. Architecture Standards

- Use Clean Architecture where application complexity justifies it.
- Separate business logic from infrastructure concerns.
- Keep domain models independent of database implementation.
- Use interfaces at meaningful architectural boundaries.
- Avoid unnecessary abstractions and overengineering.
- Use modular monolith architecture when microservices are not justified.
- Introduce microservices when independent deployment, scaling or ownership provides measurable benefits.

## 6. Dependency Injection

- Use constructor injection by default.
- Register dependencies through the built-in DI container.
- Prefer appropriate service lifetimes: Singleton, Scoped and Transient.
- Avoid service locator patterns.
- Avoid injecting the root IServiceProvider into application services without a specific reason.
- Do not inject scoped services directly into singleton services.

## 7. Exception Handling

- Use centralized exception handling middleware.
- Use ProblemDetails for standardized API errors.
- Never swallow exceptions silently.
- Catch exceptions only when recovery, translation or additional context is required.
- Avoid using exceptions for normal control flow.
- Never expose stack traces or sensitive implementation details to API clients.

## 8. Logging and Observability

- Use structured logging.
- Prefer meaningful log levels: Trace, Debug, Information, Warning, Error and Critical.
- Include correlation or trace identifiers where appropriate.
- Never log passwords, access tokens, secrets or sensitive personal data.
- Use distributed tracing and metrics for distributed applications.
- Follow OpenTelemetry conventions where applicable.

## 9. Async Programming

- Use async/await for asynchronous I/O.
- Use `CancellationToken` in long-running or cancellable operations.
- Avoid `.Result` and `.Wait()` in asynchronous application code.
- Avoid unnecessary `Task.Run` for I/O-bound operations.
- Do not use `async void` except for event handlers.
- Use `ConfigureAwait(false)` only where appropriate, particularly in reusable libraries.

## 10. API Development

- Follow REST principles where applicable.
- Use appropriate HTTP methods and status codes.
- Validate incoming requests.
- Use DTOs instead of exposing database entities directly.
- Version APIs when compatibility requirements justify it.
- Implement authentication and authorization.
- Apply rate limiting and request-size limits where appropriate.
- Document APIs using OpenAPI.

## 11. Database Standards

- Use Entity Framework Core for standard relational data access.
- Use Dapper for appropriate performance-sensitive or SQL-centric workloads.
- Avoid N+1 query patterns.
- Use asynchronous database operations.
- Use transactions for operations requiring atomicity.
- Never concatenate untrusted input into SQL statements.
- Manage schema changes through migrations.

## 12. Testing Standards

- Write unit tests for business logic.
- Write integration tests for database and API boundaries.
- Follow Arrange, Act and Assert.
- Keep tests deterministic and independent.
- Avoid testing implementation details.
- Include failure scenarios and edge cases.
- Use meaningful test names.

## 13. Security Standards

- Store secrets outside source control.
- Validate and sanitize untrusted inputs.
- Apply least-privilege access.
- Use HTTPS.
- Protect APIs with appropriate authentication and authorization.
- Keep dependencies updated.
- Avoid exposing internal exceptions or sensitive information.

## 14. Code Review Checklist

Before merging code, verify:

- [ ] Code follows naming and formatting conventions.
- [ ] SOLID principles have been considered.
- [ ] Dependencies are injected appropriately.
- [ ] Exceptions are handled correctly.
- [ ] Logging does not expose sensitive data.
- [ ] Async operations support cancellation where appropriate.
- [ ] Input validation and security are addressed.
- [ ] Unit and integration tests are included where needed.
- [ ] No secrets or credentials are committed.
- [ ] Documentation is updated where necessary.

## 15. Governance

These standards apply to all C# projects within AIEW.

Exceptions should be justified by technical requirements and documented in the relevant architecture decision record.
