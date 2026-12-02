namespace Mediatron.Sample.Application.Features.Products.Events;

internal sealed class NotificationCancellationTestHandler
    : INotificationHandler<NotificationCancellationTestEvent>
{
    public async Task Handle(
        NotificationCancellationTestEvent notification,
        CancellationToken cancellationToken)
            => await Task.Delay(Timeout.Infinite, cancellationToken);
}