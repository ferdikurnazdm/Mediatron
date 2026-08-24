using System;
using Microsoft.Extensions.DependencyInjection;

namespace Mediatron;

public sealed class Mediator : IMediator
{
    private readonly IServiceProvider _serviceProvider;

    public Mediator(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

    public async Task SendAsync<TRequest>(TRequest request, CancellationToken cancellationToken = default)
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

    public async Task<TResponse> SendAsync<TRequest, TResponse>(TRequest request, CancellationToken cancellationToken = default)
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

    public async Task PublishAsync<TNotification>(TNotification notification, CancellationToken cancellationToken = default)
        where TNotification : INotification
    {
        var handlers = _serviceProvider.GetServices<INotificationHandler<TNotification>>().ToList();

        foreach (var handler in handlers)
        {
            await handler.Handle(notification, cancellationToken);
        }
    }
}