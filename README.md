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

| Feature | What it means |
|---|---|
| ✅ Zero Bloat | Small codebase, no unnecessary dependencies. |
| ✅ CQRS Support | Send commands and queries with strong typing. |
| ✅ Pub/Sub Notifications | One event can be handled by many listeners at once. |
| ✅ Pipeline Behaviors | Add cross-cutting logic (logging, validation, etc.) around your handlers. |
| ✅ Native DI Integration | Works directly with `Microsoft.Extensions.DependencyInjection`. |
| ✅ Fully Tested | Covered by unit tests (xUnit, FluentAssertions, NSubstitute). |
| ✅ XML Documented | Full IntelliSense/documentation comments in the source code. |

---

## Requirements

- .NET 10.0 or later
- `Microsoft.Extensions.DependencyInjection`

---

## Installation

Install Mediatron from NuGet using the .NET CLI:

```bash
dotnet add package Mediatron
```

---

## Getting Started

This section walks you through the basics step by step, using a simple "create a product" example.

### Step 1 — Register Mediatron

Mediatron scans one assembly (usually your own project) and automatically finds and registers every handler it can find. You only need to do this once, when you set up your app.

```csharp
using Mediatron;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Scan the current assembly for handlers and register everything Mediatron needs
builder.Services.AddMediatron(typeof(Program).Assembly);

var app = builder.Build();
```

### Step 2 — Create a Request

A **request** describes *what* you want to happen. There are two kinds:

- `IRequest` — "do something", no result expected (like a command that just performs an action).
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

Inject `IMediator` wherever you need it (for example, in an ASP.NET Core controller) and call `SendAsync`.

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
        var productId = await _mediator.SendAsync<CreateProductCommand, int>(command);
        return Ok(new { ProductId = productId });
    }
}
```

If your request does **not** return a value, just implement `IRequest` and call the simpler overload:

```csharp
public record DeleteProductCommand(int ProductId) : IRequest;

await _mediator.SendAsync(deleteCommand);
```

---

## Notifications (Events)

Sometimes one thing happening should trigger **several** independent reactions — for example, "a product was created" might need to update stock **and** send an email. This is what **notifications** are for.

Unlike a request, a notification can have **zero, one, or many** handlers, and every registered handler will be called.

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

## Pipeline Behaviors (Advanced)

A **pipeline behavior** lets you run code **before and after** a handler runs — without touching the handler itself. This is great for things like logging, validation, or timing.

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

Mediatron automatically discovers and registers any class that implements `IPipelineBehavior<TRequest>` or `IPipelineBehavior<TRequest, TResponse>` when you call `AddMediatron`.

---

## Full Working Example

The repository includes a runnable console sample at `sample/Mediatron.Sample` that demonstrates:
- Registering Mediatron
- Sending a command that returns a value (`CreateProductCommand`)
- Publishing an event to multiple handlers (`ProductCreatedEvent`)
- Sending a command with no return value (`DeleteProductCommand`)
- A logging pipeline behavior

Run it with:

```bash
cd sample/Mediatron.Sample
dotnet run
```

---

## Running the Tests

The test suite uses **xUnit**, **FluentAssertions**, and **NSubstitute**.

```bash
dotnet test
```

---

## Project Structure

```
Mediatron/
├── src/Mediatron/              # The library itself
│   ├── Abstractions/            # Interfaces: IRequest, INotification, IPipelineBehavior, etc.
│   ├── Core/                    # IMediator and its implementation (Mediator)
│   └── Extensions/              # AddMediatron() DI registration
├── sample/Mediatron.Sample/    # A runnable example console app
└── test/Mediatron.UnitTest/    # Unit tests
```

---

## Documentation

For a deeper, guided walkthrough of every concept (requests, handlers, notifications, and pipeline behaviors), see the full documentation site built with **DocFX** in the [documentation](./index.md) folder of this repository.

To build and view it locally:

```bash
dotnet tool install -g docfx
cd docfx
docfx docfx.json --serve
```

Then open your browser at `http://localhost:8080`.

---

## Code Quality

Mediatron uses SonarQube Cloud for continuous code quality,
security, reliability, maintainability, and test coverage analysis.

View detailed analysis results on the
[SonarQube Cloud Dashboard](https://sonarcloud.io/project/overview?id=ferdikurnazdm_Mediatron).

## Contributing

Contributions are welcome! Please see [CONTRIBUTING.md](./CONTRIBUTING.md) and follow the [Code of Conduct](./CODE_OF_CONDUCT.md).

## Security

If you discover a security issue, please read [SECURITY.md](./SECURITY.md) for how to report it responsibly.

## License

Mediatron is licensed under the [MIT License](./LICENSE).
