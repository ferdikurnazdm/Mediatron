# Introduction

## What problem does Mediatron solve?

Imagine a controller in a web application. Without a mediator, it often ends up looking like this:

```csharp
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _repository;
    private readonly IEmailService _emailService;
    private readonly IStockService _stockService;
    private readonly ILogger _logger;

    // ... constructor injecting all four services ...

    public async Task<IActionResult> Create(CreateProductRequest request)
    {
        _logger.LogInformation("Creating product...");
        var product = await _repository.SaveAsync(request);
        await _stockService.CreateStockEntryAsync(product.Id);
        await _emailService.NotifyAdminAsync(product.Id);
        return Ok(product.Id);
    }
}
```

This works, but it has problems:

- The controller knows about **every** service involved. Adding a new step means editing the controller again.
- Business logic is mixed into the web layer instead of living in its own place.
- Testing the controller means mocking many dependencies at once.

## How Mediatron changes this

With Mediatron, the controller only needs **one** dependency: `IMediator`.

```csharp
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator) => _mediator = mediator;

    public async Task<IActionResult> Create(CreateProductCommand command)
    {
        var productId = await _mediator.SendAsync<CreateProductCommand, int>(command);
        return Ok(productId);
    }
}
```

The `CreateProductCommandHandler` (a separate class) contains the actual logic, and it can publish a `ProductCreatedEvent` so that stock updates and emails happen automatically through their own handlers — without the controller knowing they exist.

## The three building blocks

Mediatron is built around three simple ideas:

1. **Requests** (`IRequest`, `IRequest<TResponse>`) — describe *what* should happen. Each request has exactly **one** handler.
2. **Notifications** (`INotification`) — describe *something that already happened*. A notification can have **zero, one, or many** handlers.
3. **Pipeline Behaviors** (`IPipelineBehavior<...>`) — optional code that runs *before and after* a handler, useful for logging, validation, and similar cross-cutting logic.

The next article, [Getting Started](getting-started.md), shows you how to wire all of this up in a real project.
