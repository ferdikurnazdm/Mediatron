using System;
using Microsoft.Extensions.DependencyInjection;

namespace Mediatron;

/// <summary>
/// Default implementation of <see cref="IMediator"/> utilizing <see cref="IServiceProvider"/> for resolving handlers and pipeline behaviors.
/// </summary>
public sealed class Mediator : IMediator
{
    private readonly IServiceProvider _serviceProvider;

    /// <summary>
    /// Initializes a new instance of the <see cref="Mediator"/> class.
    /// </summary>
    /// <param name="serviceProvider">The service provider used to resolve handlers and behaviors.</param>
    public Mediator(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

    /// <inheritdoc />
    public async Task SendAsync<TRequest>(TRequest request, CancellationToken cancellationToken)
        where TRequest : IRequest
    {
        var handlers = _serviceProvider.GetServices<IRequestHandler<TRequest>>().ToList();

        if (handlers.Count == 0)
            throw new InvalidOperationException($"No handler found for {typeof(TRequest).Name}");

        if (handlers.Count > 1)
            throw new InvalidOperationException($"Multiple handlers found for {typeof(TRequest).Name}");

        var handler = handlers[0];

        var behaviors = _serviceProvider.GetServices<IPipelineBehavior<TRequest>>().Reverse().ToList();

        RequestHandlerDelegate next = () => handler.Handle(request, cancellationToken);

        foreach (var behavior in behaviors)
        {
            var currentNext = next;

            next = () => behavior.Handle(request, currentNext, cancellationToken);
        }

        await next();
    }

    /// <inheritdoc />
    public async Task<TResponse> SendAsync<TRequest, TResponse>(TRequest request, CancellationToken cancellationToken)
        where TRequest : IRequest<TResponse>
    {
        var handlers = _serviceProvider.GetServices<IRequestHandler<TRequest, TResponse>>().ToList();

        if (handlers.Count == 0)
            throw new InvalidOperationException($"No handler found for {typeof(TRequest).Name}");

        if (handlers.Count > 1)
            throw new InvalidOperationException($"Multiple handlers found for {typeof(TRequest).Name}");

        var handler = handlers[0];

        var behaviors = _serviceProvider.GetServices<IPipelineBehavior<TRequest, TResponse>>().Reverse().ToList();

        RequestHandlerDelegate<TResponse> next = () => handler.Handle(request, cancellationToken);

        foreach (var behavior in behaviors)
        {
            var currentNext = next;

            next = () => behavior.Handle(request, currentNext, cancellationToken);
        }

        return await next();
    }

    /// <inheritdoc />
    public async Task PublishAsync<TNotification>(TNotification notification, CancellationToken cancellationToken)
        where TNotification : INotification
    {
        var handlers = _serviceProvider.GetServices<INotificationHandler<TNotification>>().ToList();

        foreach (var handler in handlers)
        {
            await handler.Handle(notification, cancellationToken);
        }
    }

    /// <inheritdoc />
    public Task SendAsync<TRequest>(TRequest request) where TRequest : IRequest
        => SendAsync(request, CancellationToken.None);

    /// <inheritdoc />
    public Task<TResponse> SendAsync<TRequest, TResponse>(TRequest request) where TRequest : IRequest<TResponse>
        => SendAsync<TRequest, TResponse>(request, CancellationToken.None);

    /// <inheritdoc />
    public Task PublishAsync<TNotification>(TNotification notification) where TNotification : INotification
        => PublishAsync(notification, CancellationToken.None);
}