using Mediatron.Sample.Application.Entities;
using Mediatron.Sample.Application.Services;

namespace Mediatron.Sample.Application.Features.Products;

public sealed class GetProductQueryHandler
    : IRequestHandler<GetProductQuery, Product?>
{
    private readonly IProductService _productService;

    public GetProductQueryHandler(IProductService productService)
        => _productService = productService;

    public async Task<Product?> Handle(
        GetProductQuery request,
        CancellationToken cancellationToken)
            => await _productService.GetByIdAsync(request.Id, cancellationToken);
}
