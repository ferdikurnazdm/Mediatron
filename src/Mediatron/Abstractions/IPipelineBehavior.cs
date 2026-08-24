using System;

namespace Mediatron;

/// <summary>
/// Delegate representing the next action in the pipeline for requests that do not return a value.
/// </summary>
public delegate Task RequestHandlerDelegate();

/// <summary>
/// Delegate representing the next action in the pipeline for requests that return a response of type <typeparamref name="TResponse"/>.
/// </summary>
/// <typeparam name="TResponse">The type of response.</typeparam>
public delegate Task<TResponse> RequestHandlerDelegate<TResponse>();

/// <summary>
/// Defines a pipeline behavior to wrap around request handlers for requests that do not return a value.
/// </summary>
public interface IPipelineBehavior<in TRequest> where TRequest : IRequest
{
    /// <summary>
    /// Handles an asynchronous request in the pipeline.
    /// </summary>
    Task Handle(TRequest request, RequestHandlerDelegate next, CancellationToken cancellationToken);
}

/// <summary>
/// Defines a pipeline behavior to wrap around request handlers for requests that return a response.
/// </summary>
public interface IPipelineBehavior<in TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    /// <summary>
    /// Handles an asynchronous request in the pipeline, returning a response.
    /// </summary>
    Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken);
}