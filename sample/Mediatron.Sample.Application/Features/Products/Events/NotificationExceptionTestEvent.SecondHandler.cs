namespace Mediatron.Sample.Application.Features.Products.Events;

internal sealed class NotificationExceptionTestSecondHandler
    : INotificationHandler<NotificationExceptionTestEvent>
{
    public Task Handle(
        NotificationExceptionTestEvent notification,
        CancellationToken cancellationToken)
    {
        Console.WriteLine("[FAILED] Second handler was executed.");

        return Task.CompletedTask;
    }
}