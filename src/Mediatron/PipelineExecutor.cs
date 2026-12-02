using Microsoft.Extensions.DependencyInjection;

namespace Mediatron;

/// <summary>
/// Executes registered pipeline behaviors around request handlers.
/// </summary>
public static class PipelineExecutor
{
    /// <summary>
    /// Executes the pipeline behaviors and handler for the specified request.
    /// </summary>
    /// <typeparam name="TRequest">The type of the request.</typeparam>
    /// <param name="serviceProvider">The service provider used to resolve pipeline behaviors.</param>
    /// <param name="request">The request to execute.</param>
    /// <param name="handler">The handler responsible for processing the request.</param>
    /// <param name="cancellationToken">The token used to propagate cancellation notifications.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public static Task ExecuteAsync<TRequest>(
        IServiceProvider serviceProvider,
        TRequest request,
        IRequestHandler<TRequest> handler,
        CancellationToken cancellationToken)
        where TRequest : IRequest
    {
        ArgumentNullException.ThrowIfNull(serviceProvider);
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(handler);

        List<IPipelineBehavior<TRequest>> behaviors = serviceProvider
            .GetServices<IPipelineBehavior<TRequest>>()
            .ToList();

        if (behaviors.Count == 0)
        {
            return handler.Handle(request, cancellationToken);
        }

        behaviors.Reverse();

        RequestHandlerDelegate next = () => handler.Handle(request, cancellationToken);

        foreach (IPipelineBehavior<TRequest> behavior in behaviors)
        {
            RequestHandlerDelegate currentNext = next;

            next = () => behavior.Handle(request, currentNext, cancellationToken);
        }

        return next();
    }

    /// <summary>
    /// Executes the pipeline behaviors and handler for the specified request with a response.
    /// </summary>
    /// <typeparam name="TRequest">The type of the request.</typeparam>
    /// <typeparam name="TResponse">The type of the response.</typeparam>
    /// <param name="serviceProvider">The service provider used to resolve pipeline behaviors.</param>
    /// <param name="request">The request to execute.</param>
    /// <param name="handler">The handler responsible for processing the request.</param>
    /// <param name="cancellationToken">The token used to propagate cancellation notifications.</param>
    /// <returns>A task containing the response produced by the pipeline execution.</returns>
    public static Task<TResponse> ExecuteAsync<TRequest, TResponse>(
        IServiceProvider serviceProvider,
        TRequest request,
        IRequestHandler<TRequest, TResponse> handler,
        CancellationToken cancellationToken)
        where TRequest : IRequest<TResponse>
    {
        ArgumentNullException.ThrowIfNull(serviceProvider);
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(handler);

        List<IPipelineBehavior<TRequest, TResponse>> behaviors = serviceProvider
            .GetServices<IPipelineBehavior<TRequest, TResponse>>()
            .ToList();

        if (behaviors.Count == 0)
        {
            return handler.Handle(request, cancellationToken);
        }

        behaviors.Reverse();

        RequestHandlerDelegate<TResponse> next = () => handler.Handle(request, cancellationToken);

        foreach (IPipelineBehavior<TRequest, TResponse> behavior in behaviors)
        {
            RequestHandlerDelegate<TResponse> currentNext = next;

            next = () => behavior.Handle(request, currentNext, cancellationToken);
        }

        return next();
    }
}
