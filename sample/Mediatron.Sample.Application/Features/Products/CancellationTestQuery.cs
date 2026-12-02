namespace Mediatron.Sample.Application.Features.Products;

public sealed record CancellationTestQuery : IRequest<int>;

internal sealed class CancellationTestQueryHandler
    : IRequestHandler<CancellationTestQuery, int>
{
    public async Task<int> Handle(
        CancellationTestQuery request,
        CancellationToken cancellationToken)
    {
        await Task.Delay(Timeout.Infinite, cancellationToken);

        return 1;
    }
}