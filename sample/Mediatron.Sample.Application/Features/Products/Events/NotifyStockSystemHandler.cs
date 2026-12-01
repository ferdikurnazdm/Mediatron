using System;

namespace Mediatron.Sample.Application.Features.Products.Events;

public class NotifyStockSystemHandler : INotificationHandler<ProductCreatedEvent>
{
    public async Task Handle(ProductCreatedEvent notification, CancellationToken cancellationToken)
    {
        await Task.CompletedTask;
        Console.WriteLine($"  --> [Stock System] Ürün ID {notification.ProductId} ({notification.ProductName}) için stok kaydı açıldı.");
    }
}