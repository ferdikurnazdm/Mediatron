using Mediatron.Sample.Application.Services;

namespace Mediatron.Sample.Application.Features.Products;

public class DeleteProductCommandHandler
    : IRequestHandler<DeleteProductCommand>
{
    private readonly IProductService _productService;

    public DeleteProductCommandHandler(IProductService productService)
        => _productService = productService;

    public async Task Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[Handler] Ürün veritabanından siliniyor: ID = {request.ProductId}");

        await _productService.DeleteByIdAsync(request.ProductId, cancellationToken);

        await Task.Delay(Timeout.Infinite, cancellationToken);

        Console.WriteLine($"[Handler] Ürün başarıyla silindi.");
    }
}