using System;

using Mediatron;

namespace Snippets.Docs;

public sealed record DeleteProductCommand(int ProductId) : IRequest;

public sealed class DeleteProductCommandHandler
    : IRequestHandler<DeleteProductCommand>
{
    public Task Handle(
        DeleteProductCommand request,
        CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}

public sealed record GetProductQuery(int ProductId) : IRequest<string>;

public sealed class GetProductQueryHandler
    : IRequestHandler<GetProductQuery, string>
{
    public Task<string> Handle(
        GetProductQuery request,
        CancellationToken cancellationToken)
    {
        return Task.FromResult($"User-{request.ProductId}");
    }
}