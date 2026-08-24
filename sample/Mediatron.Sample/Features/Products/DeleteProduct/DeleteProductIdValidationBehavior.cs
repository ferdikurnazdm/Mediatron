using System;

namespace Mediatron.Sample;

public sealed class DeleteProductIdValidationBehavior
    : IPipelineBehavior<DeleteProductCommand>
{
    public async Task Handle(
        DeleteProductCommand request,
        RequestHandlerDelegate next,
        CancellationToken cancellationToken)
    {
        if (request.ProductId <= 0)
        {
            throw new ArgumentException(
                "Product Id must be greater than zero.",
                nameof(request.ProductId));
        }
    }
}