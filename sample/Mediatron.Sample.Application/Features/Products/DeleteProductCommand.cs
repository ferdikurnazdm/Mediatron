namespace Mediatron.Sample.Application.Features.Products;

public record DeleteProductCommand(Guid ProductId) : IRequest;