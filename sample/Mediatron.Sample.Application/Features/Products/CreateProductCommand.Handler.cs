using Mediatron.Sample.Application.Features.Products.Events;

namespace Mediatron.Sample.Application.Features.Products;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, int>
{
    private readonly IMediator _mediator;

    public CreateProductCommandHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[Handler] Ürün veritabanına kaydediliyor: {request.Name} ({request.Price:C})");

        int productId = 101;

        ProductCreatedEvent productCreatedEvent = new(productId, request.Name);

        Console.WriteLine("[Handler] ProductCreatedEvent fırlatılıyor (PublishAsync)...");

        await _mediator.PublishAsync(productCreatedEvent, cancellationToken);

        return productId;
    }
}
