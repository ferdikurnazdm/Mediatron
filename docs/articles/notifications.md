# Notifications (Events)

Notifications let one thing happening trigger several **independent** reactions, without those reactions knowing about each other.

## When should I use a notification instead of a request?

Use a **request** when you need exactly one specific piece of logic to run and, optionally, a result back.

Use a **notification** when something has *already happened*, and you want to let any number of other parts of your app react to it — for example: "a product was created," and now the stock system, the email service, and an analytics tracker should all respond.

## Step by step

### 1. Define the event

```csharp
public record ProductCreatedEvent(int ProductId, string ProductName) : INotification;
```

### 2. Write one or more handlers

Every handler that implements `INotificationHandler<ProductCreatedEvent>` will run when this event is published. They don't know about each other.

```csharp
public class NotifyStockSystemHandler : INotificationHandler<ProductCreatedEvent>
{
    public async Task Handle(ProductCreatedEvent notification, CancellationToken cancellationToken)
    {
        Console.WriteLine($"Stock updated for product {notification.ProductId}");
        await Task.CompletedTask;
    }
}

public class SendEmailToAdminHandler : INotificationHandler<ProductCreatedEvent>
{
    public async Task Handle(ProductCreatedEvent notification, CancellationToken cancellationToken)
    {
        Console.WriteLine($"Email sent about '{notification.ProductName}'");
        await Task.CompletedTask;
    }
}
```

### 3. Publish the event

Usually you publish an event from inside a request handler, right after the main action succeeds:

```csharp
public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, int>
{
    private readonly IMediator _mediator;

    public CreateProductCommandHandler(IMediator mediator) => _mediator = mediator;

    public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        int productId = 101; // pretend we saved it to a database

        await _mediator.PublishAsync(new ProductCreatedEvent(productId, request.Name), cancellationToken);

        return productId;
    }
}
```

When this runs, **both** `NotifyStockSystemHandler` and `SendEmailToAdminHandler` will execute.

## Good to know

- If **no** handler is registered for a notification, `PublishAsync` simply does nothing — it will not throw an error.
- Handlers currently run **one after another**, in the order they were registered, and `PublishAsync` waits for all of them to finish before returning.
- A notification handler cannot return a value, since multiple handlers might respond to the same event.
