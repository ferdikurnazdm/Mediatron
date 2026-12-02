namespace Mediatron.Sample.Application.Features.Products;

public static class GetProduct
{
    public sealed record Query(int Id) : IRequest<Response>;

    public sealed record Response(int Id, string Name);

    internal sealed class Handler : IRequestHandler<Query, Response>
    {
        public Task<Response> Handle(
            Query request,
            CancellationToken cancellationToken)
        {
            Response response = new(request.Id, "Laptop");

            return Task.FromResult(response);
        }
    }
}
