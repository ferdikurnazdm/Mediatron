using Mediatron.Sample.Application.Entities;

namespace Mediatron.Sample.Application.Features.Products;

public sealed record class UpdateProductCommand(Product Product) : IRequest;
