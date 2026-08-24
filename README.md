# Mediatron

Mediatron is a lightweight, high-performance, and clean mediator implementation built from scratch for .NET. It provides a simple implementation of the CQRS (Command Query Responsibility Segregation) pattern and Publish/Subscribe notification mechanism using modern Dependency Injection.

---

## Features

- Zero Bloat: Minimalist codebase focused purely on performance and simplicity.
- CQRS Support: Easily handle commands and queries with strong typing (`IRequest<TResponse>`, `IRequest`).
- Pub/Sub Notifications: Broadcast events to multiple registered handlers seamlessly (`INotification`).
- Native DI Integration: Works out-of-the-box with Microsoft's `Microsoft.Extensions.DependencyInjection`.
- Fully Tested: Backed by comprehensive unit tests using xUnit, FluentAssertions, and NSubstitute.
- XML Documented: Rich IntelliSense documentation for an exceptional developer experience.

---

## Installation

You can install Mediatron via the .NET CLI:

```bash
dotnet add package Mediatron
```

## Getting Started

1. Register Mediatron in Dependency Injection Scan your assembly to automatically register all handlers:

```c#
using Meditron.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Register Mediatron and scan the current assembly for handlers
builder.Services.AddMeditron(typeof(Program).Assembly);

var app = builder.Build();dotnet add package Mediatron
```


2. Creating a Request and Handler (CQRS)
Define your request implementing IRequest<TResponse> and its corresponding handler:

```c#
using Meditron.Abstractions;

// 1. Define the Command/Query
public record CreateProductCommand(string Name, decimal Price) : IRequest<int>;

// 2. Define the Handler
public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, int>
{
    public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        // Your business logic here (e.g., save to database)
        int generatedId = 42; 
        
        return await Task.FromResult(generatedId);
    }
}
```

3. Sending Requests via Mediator
Inject IMediator into your controllers or services and send the request:

```c#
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

4. Publishing Notifications (Events)
For event-driven architectures, define a notification and multiple handlers:

```c#
// 1. Define the Event
public record ProductCreatedEvent(int ProductId, string ProductName) : INotification;

// 2. Handler A (e.g., Send Email)
public class EmailNotificationHandler : INotificationHandler<ProductCreatedEvent>
{
    public async Task Handle(ProductCreatedEvent notification, CancellationToken cancellationToken)
    {
        // Send email logic...
        await Task.CompletedTask;
    }
}

// 3. Publish the Event
await _mediator.PublishAsync(new ProductCreatedEvent(42, "Laptop"));
```
## Running Tests
The test suite relies on xUnit, FluentAssertions, and NSubstitute. You can run the tests via terminal:

```bash
dotnet test
```


## License
This project is licensed under the terms of the MIT License. See the LICENSE file for details.