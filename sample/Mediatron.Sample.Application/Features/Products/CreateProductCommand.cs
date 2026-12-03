namespace Mediatron.Sample.Application.Features.Products;

public record CreateProductCommand(string Name, int Price) : IRequest<Guid>;