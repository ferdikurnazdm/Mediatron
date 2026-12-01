using System;

namespace Mediatron.Sample.Application.Features.Products.Events;

public class SendEmailToAdminHandler : INotificationHandler<ProductCreatedEvent>
{
    public async Task Handle(ProductCreatedEvent notification, CancellationToken cancellationToken)
    {
        await Task.CompletedTask;
        Console.WriteLine($"  --> [Email Service] Admin'e bildirim maili gönderildi: '{notification.ProductName}' başarıyla eklendi.");
    }
}