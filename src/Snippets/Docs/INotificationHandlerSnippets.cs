using System;

using Mediatron;

namespace Snippets.Docs;

public sealed record OrderCreatedNotification(Guid OrderId) : INotification;

public sealed class OrderCreatedNotificationHandler
    : INotificationHandler<OrderCreatedNotification>
{
    public Task Handle(
        OrderCreatedNotification notification,
        CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}