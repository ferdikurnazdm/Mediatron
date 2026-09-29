using System;

using Mediatron;

namespace Snippets.Docs;

public sealed record CreateOrderCommand(string Name) : IRequest;

public sealed class CreateOrderLoggingBehavior
    : IPipelineBehavior<CreateOrderCommand>
{
    public async Task Handle(
        CreateOrderCommand request,
        RequestHandlerDelegate next,
        CancellationToken cancellationToken)
    {
        await next();
    }
}

public sealed record GetOrderQuery(int Id) : IRequest<string>;

public sealed class GetOrderLoggingBehavior
    : IPipelineBehavior<GetOrderQuery, string>
{
    public async Task<string> Handle(
        GetOrderQuery request,
        RequestHandlerDelegate<string> next,
        CancellationToken cancellationToken)
    {
        return await next();
    }
}