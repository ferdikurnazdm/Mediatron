namespace Mediatron.Sample.Application.Features.Products.Events;

internal sealed class NotificationExceptionTestHandler
    : INotificationHandler<NotificationExceptionTestEvent>
{
    public Task Handle(
        NotificationExceptionTestEvent notification,
        CancellationToken cancellationToken)
    {
        Console.WriteLine("[First Handler] Started");

        throw new InvalidOperationException("Notification handler failed.");
    }
}