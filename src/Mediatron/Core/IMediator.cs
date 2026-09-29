using System;

namespace Mediatron;

/// <summary>
/// Defines a mediator to encapsulate request/response and publishing interaction patterns.
/// </summary>
public interface IMediator
{
    /// <summary>
    /// Asynchronously sends a request to its single registered handler without expecting a return value.
    /// </summary>
    /// <typeparam name="TRequest">The type of request being sent, implementing <see cref="IRequest"/>.</typeparam>
    /// <param name="request">The request object containing payload data.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task SendAsync<TRequest>(TRequest request)
        where TRequest : IRequest;

    /// <summary>
    /// Asynchronously sends a request to its single registered handler without expecting a return value.
    /// </summary>
    /// <typeparam name="TRequest">The type of request being sent, implementing <see cref="IRequest"/>.</typeparam>
    /// <param name="request">The request object containing payload data.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task SendAsync<TRequest>(
        TRequest request,
        CancellationToken cancellationToken)
        where TRequest : IRequest;

    /// <summary>
    /// Asynchronously sends a request to its single registered handler and returns a response.
    /// </summary>
    /// <typeparam name="TRequest">The type of request being sent, implementing <see cref="IRequest{TResponse}"/>.</typeparam>
    /// <typeparam name="TResponse">The type of response expected from the handler.</typeparam>
    /// <param name="request">The request object containing payload data.</param>
    /// <returns>A task that represents the asynchronous operation, containing the response payload.</returns>
    Task<TResponse> SendAsync<TRequest, TResponse>(TRequest request)
        where TRequest : IRequest<TResponse>;

    /// <summary>
    /// Asynchronously sends a request to its single registered handler and returns a response.
    /// </summary>
    /// <typeparam name="TRequest">The type of request being sent, implementing <see cref="IRequest{TResponse}"/>.</typeparam>
    /// <typeparam name="TResponse">The type of response expected from the handler.</typeparam>
    /// <param name="request">The request object containing payload data.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
    /// <returns>A task that represents the asynchronous operation, containing the response payload.</returns>
    Task<TResponse> SendAsync<TRequest, TResponse>(
        TRequest request,
        CancellationToken cancellationToken)
        where TRequest : IRequest<TResponse>;


    /// <summary>
    /// Asynchronously publishes a notification to all registered notification handlers.
    /// </summary>
    /// <typeparam name="TNotification">The type of notification being published, implementing <see cref="INotification"/>.</typeparam>
    /// <param name="notification">The notification object containing event data.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task PublishAsync<TNotification>(TNotification notification)
        where TNotification : INotification;

    /// <summary>
    /// Asynchronously publishes a notification to all registered notification handlers.
    /// </summary>
    /// <typeparam name="TNotification">The type of notification being published, implementing <see cref="INotification"/>.</typeparam>
    /// <param name="notification">The notification object containing event data.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task PublishAsync<TNotification>(
        TNotification notification,
        CancellationToken cancellationToken)
        where TNotification : INotification;
}