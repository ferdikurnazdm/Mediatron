namespace Mediatron.Sample.Application.Features.Products;

public sealed record GetProductNamesQuery : IRequest<List<string?>>;

internal sealed class GetProductNamesQueryHandler
    : IRequestHandler<GetProductNamesQuery, List<string?>>
{
    public Task<List<string?>> Handle(
        GetProductNamesQuery request,
        CancellationToken cancellationToken)
    {
        List<string?> products =
        [
            "Laptop",
            "Monitor",
            null
        ];

        return Task.FromResult(products);
    }
}
