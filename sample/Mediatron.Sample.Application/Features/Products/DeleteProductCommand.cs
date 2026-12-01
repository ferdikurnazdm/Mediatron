namespace Mediatron.Sample.Application.Features.Products;

public record DeleteProductCommand(int ProductId) : IRequest;