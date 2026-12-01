namespace Mediatron.Sample.Application.Features.Products;

public sealed class DeleteProductCommandValidationBehavior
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
                nameof(request));
        }

        await next();
    }
}