# Core Concepts

This page explains every important interface and class in Mediatron, in plain language.

## `IMediator`

The central entry point. It has three methods:

| Method | Purpose |
|---|---|
| `SendAsync<TRequest>(request)` | Sends a request that has **no** return value. |
| `SendAsync<TRequest, TResponse>(request)` | Sends a request and returns a `TResponse`. |
| `PublishAsync<TNotification>(notification)` | Publishes an event to **all** registered handlers. |

You get an `IMediator` instance through dependency injection — you never create it yourself.

## `IRequest` and `IRequest<TResponse>`

A **request** is a plain object describing what should happen. It carries data, not logic.

- `IRequest` — for actions with no return value (e.g. "delete this product").
- `IRequest<TResponse>` — for actions that produce a result (e.g. "create this product, give me its new ID").

```csharp
public record DeleteProductCommand(int ProductId) : IRequest;
public record CreateProductCommand(string Name, decimal Price) : IRequest<int>;
```

**Rule:** every request must have **exactly one** matching handler. If Mediatron finds zero or more than one handler for a request, it throws an `InvalidOperationException`.

## `IRequestHandler<TRequest>` and `IRequestHandler<TRequest, TResponse>`

The handler is where your actual logic lives. Implement `Handle` and put your business logic inside.

```csharp
public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, int>
{
    public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        // your logic here
        return 42;
    }
}
```

## `INotification` and `INotificationHandler<TNotification>`

A **notification** represents something that has *already happened* — an event. Unlike a request, a notification can be handled by:

- **zero** handlers (nothing happens, no error),
- **one** handler, or
- **many** handlers at the same time.

```csharp
public record ProductCreatedEvent(int ProductId, string ProductName) : INotification;

public class NotifyStockSystemHandler : INotificationHandler<ProductCreatedEvent>
{
    public async Task Handle(ProductCreatedEvent notification, CancellationToken cancellationToken)
    {
        // react to the event
        await Task.CompletedTask;
    }
}
```

Publish it with:

```csharp
await mediator.PublishAsync(new ProductCreatedEvent(42, "Laptop"));
```

See [Notifications](notifications.md) for a full walkthrough.

## `IPipelineBehavior<TRequest>` and `IPipelineBehavior<TRequest, TResponse>`

A **pipeline behavior** wraps around a handler, letting you run code before and/or after it — without changing the handler itself. Typical uses: logging, timing, and validation.

See [Pipeline Behaviors](pipeline-behaviors.md) for details and examples.

## `AddMediatron` (dependency injection)

This is the extension method you call once at startup:

```csharp
builder.Services.AddMediatron(typeof(Program).Assembly);
```

It scans the given assembly and registers:
- `IMediator` itself
- Every `IRequestHandler<...>` implementation it finds
- Every `INotificationHandler<...>` implementation it finds
- Every `IPipelineBehavior<...>` implementation it finds

You don't need to register anything by hand.

## Summary table

| Interface | Represents | How many handlers? |
|---|---|---|
| `IRequest` | An action with no result | Exactly 1 |
| `IRequest<TResponse>` | An action that returns a result | Exactly 1 |
| `INotification` | Something that already happened | 0, 1, or many |
| `IPipelineBehavior<...>` | Logic that wraps a handler | 0 or many (chained) |
