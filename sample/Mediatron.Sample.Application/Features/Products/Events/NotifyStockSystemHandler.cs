using Mediatron;
using Mediatron.Sample.Application.Features.Products.Events;

public sealed class NotifyStockSystemHandler
    : INotificationHandler<ProductCreatedEvent>
{
    public async Task Handle(
        ProductCreatedEvent notification,
        CancellationToken cancellationToken)
    {
        Console.WriteLine("[Stock Handler] Started");

        await Task.Delay(500, cancellationToken);

        Console.WriteLine("[Stock Handler] Completed");
    }
}