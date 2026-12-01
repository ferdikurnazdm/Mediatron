# Mediatron

[![NuGet Version](https://img.shields.io/nuget/v/Mediatron.svg)](https://www.nuget.org/packages/Mediatron)
[![NuGet Downloads](https://img.shields.io/nuget/dt/Mediatron?label=Downloads)](https://www.nuget.org/packages/Mediatron)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![GitHub](https://img.shields.io/badge/GitHub-ferdikurnazdm%2FMediatron-black?logo=github)](https://github.com/ferdikurnazdm/Mediatron)
[![Build](https://img.shields.io/github/actions/workflow/status/ferdikurnazdm/Mediatron/nuget.yml?branch=main&label=Build)](https://github.com/ferdikurnazdm/Mediatron/actions/workflows/nuget.yml)
[![Quality Gate Status](https://sonarcloud.io/api/project_badges/measure?project=ferdikurnazdm_Mediatron&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=ferdikurnazdm_Mediatron)
[![Coverage](https://sonarcloud.io/api/project_badges/measure?project=ferdikurnazdm_Mediatron&metric=coverage)](https://sonarcloud.io/summary/new_code?id=ferdikurnazdm_Mediatron)
[![Duplicated Lines (%)](https://sonarcloud.io/api/project_badges/measure?project=ferdikurnazdm_Mediatron&metric=duplicated_lines_density)](https://sonarcloud.io/summary/new_code?id=ferdikurnazdm_Mediatron)
[![Lines of Code](https://sonarcloud.io/api/project_badges/measure?project=ferdikurnazdm_Mediatron&metric=ncloc)](https://sonarcloud.io/summary/new_code?id=ferdikurnazdm_Mediatron)
[![Reliability Rating](https://sonarcloud.io/api/project_badges/measure?project=ferdikurnazdm_Mediatron&metric=reliability_rating)](https://sonarcloud.io/summary/new_code?id=ferdikurnazdm_Mediatron)
[![Security Rating](https://sonarcloud.io/api/project_badges/measure?project=ferdikurnazdm_Mediatron&metric=security_rating)](https://sonarcloud.io/summary/new_code?id=ferdikurnazdm_Mediatron)
[![Technical Debt](https://sonarcloud.io/api/project_badges/measure?project=ferdikurnazdm_Mediatron&metric=sqale_index)](https://sonarcloud.io/summary/new_code?id=ferdikurnazdm_Mediatron)
[![Maintainability Rating](https://sonarcloud.io/api/project_badges/measure?project=ferdikurnazdm_Mediatron&metric=sqale_rating)](https://sonarcloud.io/summary/new_code?id=ferdikurnazdm_Mediatron)

**Mediatron** is a small, fast, and easy-to-understand **mediator library for .NET**.

It helps you keep your code clean by separating "what to do" (a **request**) from "how to do it" (a **handler**). This pattern is often called **CQRS** (Command Query Responsibility Segregation), and Mediatron also supports **events** (Pub/Sub) so different parts of your app can react to something that happened, without knowing about each other.

Think of Mediatron as a **post office** for your application:

- You write a letter (a *request* or a *notification*).
- You hand it to the mediator (the *post office*).
- The mediator finds the right person (the *handler*) and delivers it.
- You never need to know who the handler is or where it lives — the mediator takes care of that.

---

## Why would I use this?

Without a mediator, your controllers and services end up calling many other services directly, and everything becomes tightly connected and hard to test.

With Mediatron:

- Your controller only talks to `IMediator`.
- Each piece of business logic lives in its own small, focused handler class.
- Adding new features means **adding a new file**, not editing old ones.
- It's easy to unit test each handler on its own.

---

## Features

| Feature                    | What it means                                                                                     |
| -------------------------- | ------------------------------------------------------------------------------------------------- |
| ✅ Zero Bloat               | Small codebase, no unnecessary dependencies.                                                      |
| ✅ CQRS Support             | Send commands and queries with strong typing.                                                     |
| ✅ Pub/Sub Notifications    | One event can be handled by many listeners at once.                                               |
| ✅ Pipeline Behaviors       | Add cross-cutting logic (logging, validation, etc.) around your handlers.                         |
| ✅ Source Generator         | `SendAsync(request)` without generic arguments, generated at compile time — no extra reflection.  |
| ✅ Compile-time Diagnostics | Analyzer rules `MED001`–`MED006` tell you when a request can't get a generated `SendAsync`.       |
| ✅ Native DI Integration    | Works directly with `Microsoft.Extensions.DependencyInjection`.                                   |
| ✅ Fully Tested             | Covered by unit tests (xUnit, FluentAssertions, NSubstitute).                                     |
| ✅ XML Documented           | Full IntelliSense/documentation comments in the source code.                                      |

---

## Requirements

- .NET 8.0 or later (the package targets `net8.0` and `net10.0`)
- `Microsoft.Extensions.DependencyInjection`

---

## Installation

```bash
dotnet add package Mediatron
```

The source generator ships **inside** the `Mediatron` package. There is no second package to install.

---

## Getting Started

### Step 1 — Register Mediatron

Mediatron scans one assembly (usually your own project) and automatically finds and registers every handler, notification handler and pipeline behavior it can find. You only need to do this once, when you set up your app.

```csharp
using Mediatron;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Scan the current assembly for handlers and register everything Mediatron needs
builder.Services.AddMediatron(typeof(Program).Assembly);

var app = builder.Build();
```

If your handlers live in several assemblies, call `AddMediatron` once per assembly.

### Step 2 — Create a Request

A **request** describes *what* you want to happen. There are two kinds:

- `IRequest` — "do something", no result expected.
- `IRequest<TResponse>` — "do something and give me a result back".

```csharp
using Mediatron;

// A request that returns an int (the new product's id)
public record CreateProductCommand(string Name, decimal Price) : IRequest<int>;
```

### Step 3 — Create a Handler

A **handler** describes *how* to do it. Every request needs **exactly one** matching handler.

```csharp
using Mediatron;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, int>
{
    public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        // Put your business logic here, e.g. save the product to a database
        int generatedId = 42;

        return await Task.FromResult(generatedId);
    }
}
```

### Step 4 — Send the Request

Inject `IMediator` wherever you need it and call `SendAsync`.

```csharp
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductCommand command)
    {
        // No generic arguments needed — the source generator infers them.
        var productId = await _mediator.SendAsync(command);
        return Ok(new { ProductId = productId });
    }
}
```

The explicit form still works and is always available:

```csharp
var productId = await _mediator.SendAsync<CreateProductCommand, int>(command);
```

If your request does **not** return a value, implement `IRequest`:

```csharp
public record DeleteProductCommand(int ProductId) : IRequest;

await _mediator.SendAsync(deleteCommand);
```

---

## Source Generator

Mediatron includes a Roslyn incremental source generator. At compile time it finds every `IRequest<TResponse>` in your project and generates a strongly typed `SendAsync` extension method for it, so you can write:

```csharp
int id = await mediator.SendAsync(new CreateProductCommand("Laptop", 35000m));
```

instead of:

```csharp
int id = await mediator.SendAsync<CreateProductCommand, int>(new CreateProductCommand("Laptop", 35000m));
```

What you get:

- **No runtime cost** — discovery happens at compile time; the generated method just calls the regular `SendAsync<TRequest, TResponse>`. No extra reflection, caching or dynamic dispatch.
- **Multi-project friendly** — each assembly gets its own generated extension class, so Clean Architecture / multi-project solutions work without name collisions. The extensions live in the `Mediatron` namespace, so `using Mediatron;` is all you need.
- **Rich response types** — nullable, array and complex generic response types are supported.
- **Zero setup** — there is nothing to enable; it runs as soon as your project references `Mediatron`.

### Limitations and diagnostics

A generated `SendAsync` is only produced for **public, non-generic, non-nested** requests whose response type is publicly accessible. Other requests keep working with the explicit `SendAsync<TRequest, TResponse>` call, and the generator reports why:

| ID       | Severity | Meaning                                                     |
| -------- | -------- | ----------------------------------------------------------- |
| `MED001` | Info     | Request type is not public.                                 |
| `MED002` | Info     | Response type is not publicly accessible.                   |
| `MED003` | Warning  | Request implements multiple `IRequest<TResponse>` interfaces. |
| `MED004` | Info     | Request is generic.                                         |
| `MED005` | Info     | Request is nested.                                          |
| `MED006` | Warning  | Request implements both `IRequest` and `IRequest<TResponse>`. |

Requests without a response (`IRequest`) don't need generation: `SendAsync(request)` already infers its type argument.

---

## Notifications (Events)

Sometimes one thing happening should trigger **several** independent reactions — for example, "a product was created" might need to update stock **and** send an email. A notification can have **zero, one, or many** handlers, and every registered handler will be called.

```csharp
// 1. Define the event
public record ProductCreatedEvent(int ProductId, string ProductName) : INotification;

// 2. Handler A – updates stock
public class NotifyStockSystemHandler : INotificationHandler<ProductCreatedEvent>
{
    public async Task Handle(ProductCreatedEvent notification, CancellationToken cancellationToken)
    {
        // update stock system...
        await Task.CompletedTask;
    }
}

// 3. Handler B – sends an email
public class SendEmailToAdminHandler : INotificationHandler<ProductCreatedEvent>
{
    public async Task Handle(ProductCreatedEvent notification, CancellationToken cancellationToken)
    {
        // send email...
        await Task.CompletedTask;
    }
}

// 4. Publish the event — both handlers above will run
await _mediator.PublishAsync(new ProductCreatedEvent(42, "Laptop"));
```

---

## Pipeline Behaviors

A **pipeline behavior** lets you run code **before and after** a handler runs — without touching the handler itself. This is great for logging, validation, or timing.

For requests without a response, implement `IPipelineBehavior<TRequest>`:

```csharp
public class DeleteProductIdValidationBehavior : IPipelineBehavior<DeleteProductCommand>
{
    public async Task Handle(
        DeleteProductCommand request,
        RequestHandlerDelegate next,
        CancellationToken cancellationToken)
    {
        if (request.ProductId <= 0)
            throw new ArgumentException("Product Id must be greater than zero.");

        // Call the next step in the pipeline (this eventually calls the handler)
        await next();
    }
}
```

For requests with a response, implement `IPipelineBehavior<TRequest, TResponse>`. Open generic behaviors apply to every request:

```csharp
public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        Console.WriteLine($"Starting {typeof(TRequest).Name}");
        var response = await next();
        Console.WriteLine($"Finished {typeof(TRequest).Name}");
        return response;
    }
}
```

Mediatron automatically discovers and registers any class that implements `IPipelineBehavior<TRequest>` or `IPipelineBehavior<TRequest, TResponse>` when you call `AddMediatron`.

---

## Upgrading to 2.0

`IRequest<TResponse>` no longer inherits from `IRequest`. Response-based and non-response requests are now separate contracts (both derive from `IBaseRequest`). If you relied on treating an `IRequest<TResponse>` as an `IRequest`, update those places. See the [CHANGELOG](https://github.com/ferdikurnazdm/Mediatron/blob/main/CHANGELOG.md) for the full list of changes.

---

## Full Working Example

The repository includes a runnable sample, split like a small Clean Architecture solution:

- `sample/Mediatron.Sample.Application` — requests, handlers, notifications, validation and logging behaviors.
- `sample/Mediatron.Sample` — a console app that registers Mediatron and runs create / update / delete scenarios, with and without a `CancellationToken`.

```bash
cd sample/Mediatron.Sample
dotnet run
```

---

## Running the Tests

The test suite uses **xUnit**, **FluentAssertions**, and **NSubstitute**, and covers both the mediator and the source generator.

```bash
dotnet test
```

Building the repository requires the .NET 10 SDK.

---

## Documentation

Guides, examples and the FAQ live in the [Wiki](https://github.com/ferdikurnazdm/Mediatron/wiki). Release notes are in the [CHANGELOG](https://github.com/ferdikurnazdm/Mediatron/blob/main/CHANGELOG.md).

---

## Code Quality

Mediatron uses SonarQube Cloud for continuous code quality, security, reliability, maintainability, and test coverage analysis.

View detailed analysis results on the [SonarQube Cloud Dashboard](https://sonarcloud.io/project/overview?id=ferdikurnazdm_Mediatron).

## Contributing

Contributions are welcome! Please see [CONTRIBUTING.md](https://github.com/ferdikurnazdm/Mediatron/blob/main/CONTRIBUTING.md) and follow the [Code of Conduct](https://github.com/ferdikurnazdm/Mediatron/blob/main/CODE_OF_CONDUCT.md).

## Security

If you discover a security issue, please read [SECURITY.md](https://github.com/ferdikurnazdm/Mediatron/blob/main/SECURITY.md) for how to report it responsibly.

## License

Mediatron is licensed under the [MIT License](https://github.com/ferdikurnazdm/Mediatron/blob/main/LICENSE).
