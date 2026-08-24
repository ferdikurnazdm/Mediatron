# Getting Started

This guide takes you from zero to a working Mediatron setup, one step at a time.

## 1. Install the package

```bash
dotnet add package Mediatron
```

Mediatron targets **.NET 10.0** and depends only on `Microsoft.Extensions.DependencyInjection`.

## 2. Register Mediatron in your application

Mediatron needs to know which assembly to scan for your handlers. This is usually the project where your handlers live.

```csharp
using Mediatron;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMediatron(typeof(Program).Assembly);

var app = builder.Build();
```

> **What does `AddMediatron` actually do?**
> It looks through the given assembly and automatically registers:
> - The `IMediator` service itself
> - Every class that implements `IRequestHandler<...>`
> - Every class that implements `INotificationHandler<...>`
> - Every class that implements `IPipelineBehavior<...>`
>
> You never need to register a handler manually.

## 3. Create your first request and handler

A request describes an action. Here we create a request that returns an `int` (the new product's ID):

```csharp
using Mediatron;

public record CreateProductCommand(string Name, decimal Price) : IRequest<int>;
```

Now create the handler that will execute this request:

```csharp
public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, int>
{
    public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        // TODO: replace with real logic, e.g. save to a database
        int generatedId = 42;
        return await Task.FromResult(generatedId);
    }
}
```

Mediatron matches the request to its handler automatically using .NET's type system — there is nothing else to configure.

## 4. Send the request

Anywhere you have access to `IMediator` (through dependency injection), you can send the request:

```csharp
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductCommand command)
    {
        var productId = await _mediator.SendAsync<CreateProductCommand, int>(command);
        return Ok(new { ProductId = productId });
    }
}
```

That's it — you have a fully working request/handler pair.

## 5. What if I don't need a return value?

Use `IRequest` (without a generic type) instead of `IRequest<TResponse>`:

```csharp
public record DeleteProductCommand(int ProductId) : IRequest;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand>
{
    public async Task Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        // delete logic here
        await Task.CompletedTask;
    }
}
```

And send it with the simpler overload:

```csharp
await _mediator.SendAsync(deleteCommand);
```

## Next steps

- Learn about all the available interfaces in [Core Concepts](core-concepts.md).
- Learn how to broadcast an event to many handlers at once in [Notifications](notifications.md).
- Learn how to add logging or validation around your handlers in [Pipeline Behaviors](pipeline-behaviors.md).
