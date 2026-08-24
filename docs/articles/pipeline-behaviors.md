# Pipeline Behaviors

Pipeline behaviors let you run code **before and after** a handler runs, without modifying the handler itself. This is the right place for things like logging, timing, or validation that should apply consistently across many handlers.

## How it works

Think of a pipeline behavior as a wrapper around your handler. When a request is sent, Mediatron builds a chain: each behavior calls `next()` to move on to the next step, until finally the real handler runs.

```
Request sent
   │
   ▼
Behavior 1  ──▶  Behavior 2  ──▶  ...  ──▶  Actual Handler
   ▲                                              │
   └──────────────── result flows back ───────────┘
```

## Example: a logging behavior

This behavior logs when a request starts and finishes, and how long it took, for **any** request that returns a value:

```csharp
public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
        => _logger = logger;

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var stopwatch = Stopwatch.StartNew();

        var response = await next(); // calls the next behavior, or the handler itself

        stopwatch.Stop();
        Console.WriteLine($"{requestName} finished in {stopwatch.ElapsedMilliseconds}ms");

        return response;
    }
}
```

Because this class is **generic** (`<TRequest, TResponse>`), it automatically applies to **every** request in your application once registered — you don't need to write one behavior per request type.

## Example: a validation behavior

This one only applies to a single, specific request type, and stops the pipeline early if validation fails:

```csharp
public sealed class DeleteProductIdValidationBehavior : IPipelineBehavior<DeleteProductCommand>
{
    public async Task Handle(
        DeleteProductCommand request,
        RequestHandlerDelegate next,
        CancellationToken cancellationToken)
    {
        if (request.ProductId <= 0)
            throw new ArgumentException("Product Id must be greater than zero.");

        await next();
    }
}
```

Notice that this example **does not call `next()`** if validation fails — this stops the request before it ever reaches the handler.

## Registering behaviors

You don't need to register behaviors manually. `AddMediatron` automatically finds and registers any class implementing `IPipelineBehavior<TRequest>` or `IPipelineBehavior<TRequest, TResponse>` in the scanned assembly, including generic ones like `LoggingBehavior<,>` above.

## When should I use a pipeline behavior?

Good candidates for pipeline behaviors:
- Logging and performance timing
- Input validation
- Authorization checks
- Retrying or catching specific exceptions

If the logic is specific to a single feature and won't be reused elsewhere, it's often simpler to just put it directly inside that handler.
