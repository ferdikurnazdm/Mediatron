using Mediatron.Sample.Application.Entities;
using Mediatron.Sample.Application.Services;

namespace Mediatron.Sample.Application.Features.Products;

public sealed class UpdateProductCommandHandler
    : IRequestHandler<UpdateProductCommand>
{
    private readonly IProductService _productService;

    public UpdateProductCommandHandler(IProductService productService)
        => _productService = productService;

    public async Task Handle(
        UpdateProductCommand request,
        CancellationToken cancellationToken)
    {
        Product? oldProduct = await _productService.GetByIdAsync(
            request.Product.Id,
            cancellationToken);

        if (oldProduct is null)
        {
            throw new Exception("Product is null.");
        }

        oldProduct.Name = request.Product.Name;

        oldProduct.Price = request.Product.Price;

        await _productService.UpdateAsync(oldProduct, cancellationToken);
    }
}
