using Mediatron.Sample.Application.Entities;
using Mediatron.Sample.Application.Features.Products.Events;
using Mediatron.Sample.Application.Services;

namespace Mediatron.Sample.Application.Features.Products;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Guid>
{
    private readonly IMediator _mediator;
    private readonly IProductService _productService;

    public CreateProductCommandHandler(
        IMediator mediator,
        IProductService productService)
    {
        _mediator = mediator;
        _productService = productService;
    }

    public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[Handler] Ürün veritabanına kaydediliyor: {request.Name} ({request.Price:C})");

        Product product = new(request.Name, request.Price);

        var productId = await _productService.AddAsync(product, cancellationToken);

        ProductCreatedEvent @event = new(productId, request.Name);

        Console.WriteLine("[Handler] ProductCreatedEvent fırlatılıyor (PublishAsync)...");

        await _mediator.PublishAsync(@event, cancellationToken);

        return productId;
    }
}
