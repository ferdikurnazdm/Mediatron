using System;

namespace Mediatron.Sample.Application.Features.Products;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand>
{
    public async Task Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[Handler] Ürün veritabanından siliniyor: ID = {request.ProductId}");
        
        // Veritabanından silme simülasyonu
        await Task.Delay(100, cancellationToken);
        
        Console.WriteLine($"[Handler] Ürün başarıyla silindi.");
    }
}