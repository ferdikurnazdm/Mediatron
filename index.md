---
title: Mediatron Documentation
---

# Welcome to Mediatron

**Mediatron** is a lightweight, easy-to-learn **mediator library for .NET**. It helps you write clean, decoupled code by separating *what* should happen (a request) from *how* it happens (a handler).

If you have never used a mediator library before, don't worry — this documentation starts from the very beginning and explains everything in plain language.

## Where should I start?

- New to Mediatron? Start with **[Introduction](docs/articles/introduction.md)** to understand the core idea in two minutes.
- Ready to write code? Go to **[Getting Started](docs/articles/getting-started.md)**.
- Want to know all the building blocks? Read **[Core Concepts](docs/articles/core-concepts.md)**.
- Need events that trigger multiple reactions? See **[Notifications](docs/articles/notifications.md)**.
- Want logging, validation, or timing around your handlers? See **[Pipeline Behaviors](docs/articles/pipeline-behaviors.md)**.
- Looking for the exact classes and methods? See the **[API Reference](docs/api/index.md)**.
- Have a question? Check the **[FAQ](docs/articles/faq.md)**.

## Quick example

```csharp
// 1. Define what you want to happen
public record CreateProductCommand(string Name, decimal Price) : IRequest<int>;

// 2. Define how it happens
public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, int>
{
    public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        => await Task.FromResult(42);
}

// 3. Ask the mediator to do it
var productId = await mediator.SendAsync<CreateProductCommand, int>(
    new CreateProductCommand("Laptop", 35000m));
```

That's the whole idea. The rest of this documentation shows you how to put it to work in a real application.
