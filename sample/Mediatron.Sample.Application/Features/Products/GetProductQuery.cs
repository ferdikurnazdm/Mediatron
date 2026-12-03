using Mediatron.Sample.Application.Entities;

namespace Mediatron.Sample.Application.Features.Products;


public sealed record GetProductQuery(Guid Id) : IRequest<Product?>;
