
namespace Mediatron.Sample.Application.Features.Products.Events;

public sealed class SendEmailToAdminHandler
    : INotificationHandler<ProductCreatedEvent>
{
    public async Task Handle(
        ProductCreatedEvent notification,
        CancellationToken cancellationToken)
    {
        Console.WriteLine("[Email Handler] Started");

        await Task.Delay(100, cancellationToken);

        Console.WriteLine("[Email Handler] Completed");
    }
}